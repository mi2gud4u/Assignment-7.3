namespace Assignment_7._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BST tree = new BST();
            tree.Add(8);
            tree.Add(3);
            tree.Add(10);
            tree.Add(1);
            tree.Add(6);

            int val = 3;

            tree.Search(val);

        }
    }
}
