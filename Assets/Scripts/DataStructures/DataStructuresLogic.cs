using System.Collections.Generic;
using UnityEngine;

namespace DataStructureDungeon.DataStructures
{
    // A shared library holding pure static logic/algorithms 
    // to be visualized or interactively executed by the PuzzleSystem.
    public static class DataStructuresLogic
    {
        // ------------- STACK -------------
        public static void StackPush<T>(Stack<T> stack, T item)
        {
            stack.Push(item);
            Debug.Log($"[Logic] Pushed {item} onto Stack.");
        }

        public static T StackPop<T>(Stack<T> stack)
        {
            if (stack.Count > 0)
            {
                T item = stack.Pop();
                Debug.Log($"[Logic] Popped {item} from Stack.");
                return item;
            }
            Debug.LogWarning("[Logic] Stack is empty!");
            return default;
        }

        // ------------- QUEUE -------------
        public static void QueueEnqueue<T>(Queue<T> queue, T item)
        {
            queue.Enqueue(item);
            Debug.Log($"[Logic] Enqueued {item} to Queue.");
        }

        public static T QueueDequeue<T>(Queue<T> queue)
        {
            if (queue.Count > 0)
            {
                T item = queue.Dequeue();
                Debug.Log($"[Logic] Dequeued {item} from Queue.");
                return item;
            }
            Debug.LogWarning("[Logic] Queue is empty!");
            return default;
        }

        // ------------- ARRAY -------------
        public static void ArrayInsert<T>(T[] array, int index, T item)
        {
            if (index >= 0 && index < array.Length)
            {
                array[index] = item;
                Debug.Log($"[Logic] Inserted {item} at index {index}.");
            }
            else
            {
                Debug.LogWarning("[Logic] Array index out of bounds!");
            }
        }

        public static void ArraySort(int[] array)
        {
            System.Array.Sort(array);
            Debug.Log($"[Logic] Array sorted: {string.Join(", ", array)}");
        }

        // ------------- TREE -------------
        public class TreeNode<T>
        {
            public T value;
            public TreeNode<T> left;
            public TreeNode<T> right;

            public TreeNode(T val)
            {
                value = val;
                left = null;
                right = null;
            }
        }
        
        public static void InsertBST(TreeNode<int> root, int value)
        {
            if (value < root.value)
            {
                if (root.left == null) root.left = new TreeNode<int>(value);
                else InsertBST(root.left, value);
            }
            else
            {
                if (root.right == null) root.right = new TreeNode<int>(value);
                else InsertBST(root.right, value);
            }
        }
    }
}
