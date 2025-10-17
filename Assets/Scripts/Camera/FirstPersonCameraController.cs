using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class FirstPersonCameraController : MonoBehaviour
{
    [SerializeField] private FirstPersonCameraSettingsSO cameraSettings;
    [SerializeField] private DataSet dataSet;
    private InputSystem_Actions _controls;
    private InputAction _lookAction;
    private InputAction _grabAction;

    private DataNode _hitNode;
    private DataNode _releaseNode;
    private Vector2 _previousMousePos;
    private Queue<float> _recentMotions; // Stores motion history
    
    private int _lastHitIndex = 0;
    private float _rotationXAxis = 0f;
    private float _rotationYAxis = 0f;
    private float _smoothedVerticalVelocity;
    private bool _isHolding;
    
    private void Awake()
    {
        // Set up input controls
        _controls = new InputSystem_Actions();
        _lookAction = _controls.Player.Look;
        _grabAction = _controls.Player.Grab;
        
        // set up our motion history queue,
        _recentMotions = new Queue<float>();
        
        // and set up our input controls and callbacks
        _grabAction.started += _ => TrySelectNode();
        _grabAction.canceled += _ => ReleaseNode();
        
        // Lock the cursor to the screen and remove it from view since we are using a reticle
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Start()
    {
        // Get the camera's current rotation angles in degrees
        Vector3 angles = transform.eulerAngles;
        _rotationYAxis = angles.y; // Store the left/right rotation
        _rotationXAxis = angles.x; // Store the up/down rotation
    }
    
    private void OnEnable() => _controls.Enable();
    private void OnDisable() => _controls.Disable();
    
    private void Update()
    {
        HandleCameraMotion();
        
        if (!_isHolding) return;
        UpdateSelectedNodePosition();
    }

    private void HandleCameraMotion()
    {
        Vector2 currentMousePos = _lookAction.ReadValue<Vector2>();
        float mouseX = currentMousePos.x * cameraSettings.Sensitivity;
        float mouseY = currentMousePos.y * cameraSettings.Sensitivity;

        TrackMouseMotion(currentMousePos);
        
        // Avoid inverted controls
        float newVerticalRotation = _rotationXAxis - mouseY;
        
        // Get the rotation limits
        _rotationXAxis = Mathf.Clamp(newVerticalRotation, cameraSettings.MinVerticalRotation,
            cameraSettings.MaxVerticalRotation);
        
        _rotationYAxis += mouseX;
        
        // Conversion for smooth interpolation
        Quaternion targetRotation = Quaternion.Euler(_rotationXAxis, _rotationYAxis, 0);
        
        // Blend the rotation with a smoothing behavior
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 
            cameraSettings.LerpSpeed
        );
    }
    
    /// <summary>
    /// Keeps track of mouse motion by adding it to a revolving door queue.
    /// </summary>
    private void TrackMouseMotion(Vector2 currentMousePos)
    {
        // Get the mouse position and its movement per sec
        float rawVerticalVelocity = (currentMousePos.y - _previousMousePos.y) / Time.deltaTime;
        
        // Reduce jittery movement
        _smoothedVerticalVelocity = Mathf.Lerp(_smoothedVerticalVelocity, rawVerticalVelocity, 0.8f);
        
        // Store the smooth motion history in a queue
        _recentMotions.Enqueue(_smoothedVerticalVelocity);
        
        // Remove the oldest motion if the queue is too large
        if (_recentMotions.Count > Mathf.RoundToInt(0.15f / Time.deltaTime))
        {
            _recentMotions.Dequeue();
        }

        // Update the previous position for the next frame
        _previousMousePos = currentMousePos;
    }
    
    private void UpdateSelectedNodePosition()
    {
        Vector3 targetPosition = new Vector3(transform.forward.x * 8, _hitNode.transform.position.y, _hitNode.transform.position.z);
        _hitNode.transform.position = Vector3.Lerp(_hitNode.transform.position, targetPosition, Time.deltaTime);
    }

    private void TrySelectNode()
    {
        // Try to hit a node with a new ray
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out var hit, 7) && hit.collider.CompareTag("Node"))
        {
            _recentMotions.Clear();
            _smoothedVerticalVelocity = 0f;
            
            // Debug.Log($"Hit {hit.transform.name}");
            _hitNode = hit.transform.GetComponent<DataNode>();
            
            if (_hitNode == null) return;

            List<DataNode> dataNodes = dataSet.gameObject.GetComponent<DataSet>().nodes;
            
            int index = dataNodes.IndexOf(_hitNode);
            dataSet.SelectNodeAtIndex(index);
            
            _lastHitIndex = index;
            _isHolding = true;
            
            // The position where the node is grabbed becomes the baseline for motion tracking (in TrackMouseMotion())
            _previousMousePos = _lookAction.ReadValue<Vector2>();
        }
    }
    
    private void ReleaseNode()
    {
        if (!_isHolding) return;
        
        List<DataNode> dataNodes = dataSet.gameObject.GetComponent<DataSet>().nodes;
        
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out var hit, 20))
        {
            // Debug.Log($"Hit {hit.transform.name}");
            _releaseNode = hit.transform.GetComponent<DataNode>();
            
            int index = dataNodes.IndexOf(_releaseNode);
            dataSet.SelectNodeAtIndex(index);
        }
        else
        {
            if (transform.forward.x < -0.05)
            {
                dataSet.SelectNodeAtIndex(0);
            }
            else if (transform.forward.x > 0.05)
            {
                dataSet.SelectNodeAtIndex(dataNodes.Count);
            }
            else
            {
                dataSet.SelectNodeAtIndex(_lastHitIndex);
            }
        }
        _isHolding = false;
        
        _recentMotions.Clear();
        _smoothedVerticalVelocity = 0f;
    }
}
