using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7._3
{
    internal class Node
    {
        public int data;
        public Node left;
        public Node right;

        public Node(int value)
        {
            this.data = value;
            this.left = null;
            this.right = null;
        }
    }

    class BST
    {
        private Node root;
        public Node Root
        {
            get { return root; }
        }

        public BST()
        {
            this.root = null;
        }

        public void Add(int value)
        {
            Node newNode = new Node(value);
            Node temp = null;

            if (this.root == null)
            {
                this.root = newNode;
                return;
            }

            Node tempRoot = this.root;

            while (tempRoot != null)
            {
                temp = tempRoot;

                if (value == tempRoot.data)
                {
                    Console.WriteLine("Value already exists in the tree. Duplicate values are not allowed.");
                    return;
                }
                else if (value < tempRoot.data)
                    tempRoot = tempRoot.left;
                else
                    tempRoot = tempRoot.right;
            }

            if (value < temp.data)
                temp.left = newNode;
            else
                temp.right = newNode;
        }


        public void Search(int val)
        {
            Node temp = root;

            while (temp != null)
            {
                if (temp.data == val)
                {
                    Console.WriteLine("Search found with subtree: ");
                    PrintSubtree(temp);
                    return;
                }
                else if (val < temp.data)
                    temp = temp.left;
                else
                    temp = temp.right;
            }
            Console.WriteLine("Search not found.");
            
        }

        public void PrintSubtree(Node tempRoot)
        {
            if (tempRoot == null)
                return;

            PrintSubtree(tempRoot.left);
            Console.Write(tempRoot.data + " ");
            PrintSubtree(tempRoot.right);
        }
    }

}
