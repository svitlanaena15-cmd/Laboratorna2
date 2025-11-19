using System;
using System.Collections;
using System.Collections.Generic;

namespace Laboratorna2
{
    public class Vector
    {
        public string? LineColor { get; set; }
        public double X { get; set; }
        public double Y { get; set; }

        public Vector() { }

        public Vector(string lineColor, double x, double y)
        {
            LineColor = lineColor;
            X = x;
            Y = y;
        }

        public double Length()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public void IncreaseBy(double delta)
        {
            if (delta == 0) return;
            double len = Length();
            if (len == 0)
            {
                X = delta;
                Y = 0;
                return;
            }
            double ratio = (len + delta) / len;
            X *= ratio;
            Y *= ratio;
        }

        public override string ToString()
        {
            var color = LineColor ?? "null";
            return $"Vector(Color={color}, X={X:F2}, Y={Y:F2}, Length={Length():F2})";
        }
    }

    public class VectorLengthComparer : IComparer<Vector?>
    {
        public int Compare(Vector? a, Vector? b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;
            return a.Length().CompareTo(b.Length());
        }
    }

    public class TreeNode<T> where T : class
    {
        public T? Value { get; set; }
        public TreeNode<T>? Left { get; set; }
        public TreeNode<T>? Right { get; set; }

        public TreeNode(T value)
        {
            Value = value;
        }
    }

    public class BinaryTree<T> : IEnumerable<T> where T : class
    {
        private TreeNode<T>? root;
        private readonly IComparer<T?>? comparer;

        public BinaryTree(IComparer<T?>? comparer = null)
        {
            this.comparer = comparer;
        }

        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (root == null)
            {
                root = new TreeNode<T>(item);
                return;
            }
            AddTo(root, item);
        }

        private void AddTo(TreeNode<T> node, T item)
        {
            int cmp = Compare(item, node.Value!);
            if (cmp < 0)
            {
                if (node.Left == null) node.Left = new TreeNode<T>(item);
                else AddTo(node.Left, item);
            }
            else
            {
                if (node.Right == null) node.Right = new TreeNode<T>(item);
                else AddTo(node.Right, item);
            }
        }

        private int Compare(T a, T b)
        {
            if (comparer != null) return comparer.Compare(a, b);
            if (a is IComparable<T> ia) return ia.CompareTo(b);
            if (a is IComparable ia2) return ia2.CompareTo(b);
            throw new InvalidOperationException("No comparer provided and T does not implement IComparable<T> or IComparable.");
        }

        public IEnumerable<T> PreOrder()
        {
            if (root == null) yield break;
            var stack = new Stack<TreeNode<T>>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var node = stack.Pop();
                if (node.Value != null) yield return node.Value;
                if (node.Right != null) stack.Push(node.Right);
                if (node.Left != null) stack.Push(node.Left);
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new PreorderEnumerator(root);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        private class PreorderEnumerator : IEnumerator<T>
        {
            private readonly TreeNode<T>? start;
            private Stack<TreeNode<T>>? stack;
            public T Current { get; private set; }

            object System.Collections.IEnumerator.Current => Current;

            public PreorderEnumerator(TreeNode<T>? root)
            {
                start = root;
                stack = new Stack<TreeNode<T>>();
                if (start != null) stack.Push(start);
                Current = null!;
            }

            public bool MoveNext()
            {
                if (stack == null || stack.Count == 0) return false;
                var node = stack.Pop();
                Current = node.Value!;
                if (node.Right != null) stack.Push(node.Right);
                if (node.Left != null) stack.Push(node.Left);
                return true;
            }

            public void Reset()
            {
                stack = new Stack<TreeNode<T>>();
                if (start != null) stack.Push(start);
                Current = null!;
            }

            public void Dispose() { }
        }

        public List<T> ToListPreOrder()
        {
            var list = new List<T>();
            foreach (var v in PreOrder()) list.Add(v);
            return list;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Лабораторна (Варіант 7 Cітлана Єна) — Vector ===\n");

            var v1 = new Vector("Red", 3, 4);
            var v2 = new Vector("Blue", -2, 0);
            var v3 = new Vector("Green", 0, 0);

            Console.WriteLine("Вихідні вектори:");
            Console.WriteLine(v1);
            Console.WriteLine(v2);
            Console.WriteLine(v3);
            Console.WriteLine();

            Console.WriteLine("--- Демонстрація масиву Vector[] ---");
            Vector[] arr = new Vector[3] { v1, v2, v3 };
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"arr[{i}] = {arr[i]}");
            }
            arr[1].IncreaseBy(3);
            Console.WriteLine("Після IncreaseBy(3) для arr[1]: " + arr[1]);
            Console.WriteLine();

            Console.WriteLine("--- Демонстрація ArrayList (non-generic) ---");
            ArrayList al = new ArrayList();
            al.Add(v1);
            al.Add(v2);
            al.Add(v3);
            al.Add("oops string");

            Console.WriteLine("ArrayList містить:");
            for (int i = 0; i < al.Count; i++)
            {
                var item = al[i];
                Console.WriteLine($"al[{i}] = {item} (тип {(item == null ? "null" : item.GetType().ToString())})");
            }
            for (int i = 0; i < al.Count; i++)
            {
                if (al[i] is Vector vec && vec.Length() > 4)
                {
                    Console.WriteLine($"Знайдено в ArrayList довгий вектор: {vec}");
                    break;
                }
            }
            al.Remove("oops string");
            Console.WriteLine("Після видалення рядка, розмір ArrayList = " + al.Count);
            Console.WriteLine();

            Console.WriteLine("--- Демонстрація List<Vector> (generic) ---");
            List<Vector> list = new List<Vector>();
            list.AddRange(new[] { v1, v2, v3 });
            var v4 = new Vector("Black", 1, 1);
            list.Add(v4);
            Console.WriteLine("List після додавання v4:");
            foreach (var v in list) Console.WriteLine(v);

            var found = list.Find(vec => vec.LineColor == "Blue");
            Console.WriteLine("Знайдено по кольору Blue: " + (found ?? (object)"(не знайдено)"));

            list.RemoveAll(vec => vec.Length() < 1.0);
            Console.WriteLine("List після RemoveAll(len < 1.0):");
            foreach (var v in list) Console.WriteLine(v);
            Console.WriteLine();

            Console.WriteLine("--- BinaryTree<Vector> (generic) з VectorLengthComparer ---");
            var tree = new BinaryTree<Vector>(new VectorLengthComparer());
            tree.Add(v1);
            tree.Add(v2);
            tree.Add(v3);
            tree.Add(v4);

            Console.WriteLine("Обхід дерева (preorder) через явний виклик PreOrder():");
            foreach (var vec in tree.PreOrder())
            {
                Console.WriteLine(vec);
            }

            Console.WriteLine("Обхід дерева (preorder) через foreach (IEnumerable<T>):");
            foreach (var vec in tree)
            {
                Console.WriteLine(vec);
            }
            Console.WriteLine();

            var listFromTree = tree.ToListPreOrder();
            Console.WriteLine("Список з дерева до сортування:");
            listFromTree.ForEach(Console.WriteLine);
            listFromTree.Sort(new VectorLengthComparer());
            Console.WriteLine("Список з дерева після сортування по довжині (зростання):");
            listFromTree.ForEach(Console.WriteLine);

            Console.WriteLine("\n=== Кінець демонстрації ===");
        }
    }
}
