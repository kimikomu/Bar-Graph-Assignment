using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

public class DataSetTests : MonoBehaviour
{
    private DataNode _head;
    private DataNode _head2;

    [SerializeField] private DataSet firstSet;
    [SerializeField] private DataSet secondSet;
    
    private void Awake()
    {
        /*_head = firstSet.nodes[0];
        _head2 = secondSet.nodes[0];
        
        for (int i = 0; i < firstSet.nodes.Count - 1; i++)
        {
            firstSet.nodes[i].next = firstSet.nodes[i + 1];
        }
        
        for (int i = 0; i < secondSet.nodes.Count - 1; i++)
        {
            secondSet.nodes[i].next = secondSet.nodes[i + 1];
        }*/
    }

    private void Start()
    {
        Test();
    }

    private void Test()
    {
        DataNode answer = CombineLinkedLists(_head, _head2);
        WriteLinkedList(answer);
    }

    private void WriteLinkedList(DataNode head)
    {
        DataNode current = head;
        while (current != null)
        {
            Debug.Log((current.data).ToString());
            current = current.next;
        }
    }

    private void WriteLinkedListRecursively(DataNode head)
    {
        if (head == null) return;
        Debug.Log((head.data).ToString());
        WriteLinkedListRecursively(head.next);
    }

    private int[] GetArrayFromLinkedList(DataNode head)
    {
        List<int> list = new List<int>();
        DataNode current = head;
        while (current != null)
        {
            list.Add(current.data);
            current = current.next;
        }
        return list.ToArray();
    }

    private int[] GetArrayFromLinkedListRecursively(DataNode head)
    {
        List<int> list = new List<int>();
        FillValues(head, ref list);
        return list.ToArray();
    }

    private void FillValues(DataNode head, ref List<int> list)
    {
        if (head == null) return;
        list.Add(head.data);
        FillValues(head.next, ref list);
    }

    private int GetSumOfLinkedList(DataNode head)
    {
        int sum = 0;
        DataNode current = head;
        while (current != null)
        {
            sum += current.data;
            current = current.next;
        }

        return sum;
    }

    private bool FindElementInLinkedList(int target, DataNode head)
    {
        DataNode current = head;
        while (current != null)
        {
            if (current.data == target) return true;
            current = current.next;
        }
        return false;
    }
    
    private bool FindElementInLinkedListRecursive(int target, DataNode head)
    {
        if (head == null) return false;
        return head.data == target || FindElementInLinkedList(target, head.next);
    }

    private int ReturnValAtIndex(int index, DataNode head)
    {
        int count = 0;
        DataNode current = head;
        while (current != null)
        {
            if (index == count) return current.data;
            current = current.next;
            count++;
        }
        return -1;
    }

    private int ReturnValAtIndexRecursively(int index, DataNode head)
    {
        if (head == null) return -1;
        if (index == 0) return head.data;
        return ReturnValAtIndexRecursively(index - 1, head.next);
    }

    private DataNode ReverseLinkedList(DataNode head)
    {
        DataNode current = head;
        DataNode previous = null;

        while (current != null)
        {
            var next = current.next;
            current.next = previous;
            previous = current;
            current = next;
        }

        return previous;
    }

    // Less efficient than iterative (regular) version
    private DataNode ReverseLinkedListRecursively(DataNode head, DataNode previous = null)
    {
        if (head == null) return previous;
        
        DataNode next = head.next;
        head.next = previous;
        return ReverseLinkedListRecursively(next, head);
    }


    private DataNode CombineLinkedLists(DataNode head1, DataNode head2)
    {
       if (secondSet == null) return null;
       
       DataNode tail = head1;
       DataNode current1 = head1.next;
       DataNode current2 = head2;
       
       int count = 0;

       while (current1 != null && current2 != null)
       {
           if (count % 2 != 0)
           {
               tail.next =  current1;
               current1 = current1.next;
           }
           else
           {
               tail.next = current2;
               current2 = current2.next;
           }
           tail = tail.next;
           count++;
       }

       if (current1 != null) tail.next = current1;
       if (current2 != null) tail.next = current2;

       return head1;
    }
}
