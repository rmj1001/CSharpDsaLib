namespace CSharpDsaLib.DataStructures;

public class BsNode
{
    public int Value;
    public BsNode? Left;
    public BsNode? Right;

    // ReSharper disable once ConvertToPrimaryConstructor
    public BsNode(int value, BsNode? left = null, BsNode? right = null)
    {
        this.Value = value;
        this.Left = left;
        this.Right = right;
    }
}

public class BsTree
{
    private BsNode? _root;

    // ReSharper disable once ConvertToPrimaryConstructor
    public BsTree(BsNode? root = null)
    {
        this._root = root;
    }

    // Check if root does not exist
    public bool IsEmpty()
    {
        return this._root == null;
    }

    // Insert a node based on if it is greater or less than a node
    // in the tree. If it is equal to a node, don't create a new node.
    public BsNode? Insert(int value)
    {
        var result = this.InsertRecursive(this._root, value);

        if (this._root == null)
        {
            this._root = result;
        }

        return result;
    }

    private BsNode? InsertRecursive(BsNode? node, int value)
    {
        if (node == null)
        {
            return new BsNode(value);
        }

        if (value == node.Value)
        {
            return node;
        }

        else if (value < node.Value)
        {
            node.Left = this.InsertRecursive(node.Left, value);
        }

        else if (value > node.Value)
        {
            node.Right = this.InsertRecursive(node.Right, value);
        }

        return node;
    }

    // Determine if a value is present in the tree
    public bool HasValue(int value)
    {
        return this.HasValueRecursive(this._root, value);
    }

    private bool HasValueRecursive(BsNode? node, int value)
    {
        if (node == null)
        {
            return false;
        }

        if (node.Value == value)
        {
            return true;
        }

        if (value < node.Value)
        {
            return this.HasValueRecursive(node.Left, value);
        }

        if (value > node.Value)
        {
            return this.HasValueRecursive(node.Right, value);
        }

        return false;
    }

    // Get a node from the tree if it contains the value
    public BsNode? GetNode(int value)
    {
        return this.GetNodeRecursive(this._root, value);
    }

    private BsNode? GetNodeRecursive(BsNode? node, int value)
    {
        if (node == null)
        {
            return null;
        }

        if (node.Value == value)
        {
            return node;
        }

        if (value < node.Value)
        {
            return this.GetNodeRecursive(node.Left, value);
        }

        if (value > node.Value)
        {
            return this.GetNodeRecursive(node.Right, value);
        }

        return null;
    }

    // Remove a node from the tree with the value while
    // preserving its descendant nodes (nodes on left/right
    // from the deleted node)
    public void Delete(int value)
    {
        this._root = this.DeleteRecursive(this._root, value);
    }

    private BsNode? DeleteRecursive(BsNode? node, int value)
    {
        if (node == null)
        {
            return null;
        }

        if (value < node.Value)
        {
            node.Left = this.DeleteRecursive(node.Left, value);
        }

        else if (value > node.Value)
        {
            node.Right = this.DeleteRecursive(node.Right, value);
        }

        else
        {
            if (node.Left == null)
            {
                BsNode? temp = node.Right;
                node = null;
                return temp;
            }

            else if (node.Right == null)
            {
                BsNode? temp = node.Left;
                node = null;
                return temp;
            }

            int? minimum = this.MinimumValue(node.Right);

            if (minimum == null)
            {
                return node;
            }
            else
            {
                node.Value = (int)minimum;
                node.Right = this.DeleteRecursive(node.Right, node.Value);
            }
        }

        return node;
    }

    // Get the left-most value from a node
    // in the tree
    private int? MinimumValue(BsNode? node = null)
    {
        if (node == null)
        {
            if (this._root == null)
            {
                return null;
            }
            else
            {
                node = this._root;
            }
        }

        while (node.Left != null)
        {
            node = node.Left;
        }

        return node.Value;
    }

    // Create a list of values from the tree
    // Root value, left values, right values
    public List<int> PreOrder()
    {
        List<int> items = new List<int>();
        
        this.PreOrderRecursive(this._root, items);

        return items;
    }

    private void PreOrderRecursive(BsNode? node, List<int> list)
    {
        if (node == null)
        {
            return;
        }
        else
        {
            list.Add(node.Value);
            this.PreOrderRecursive(node.Left, list);
            this.PreOrderRecursive(node.Right, list);
        }
    }

    // Create a list of values from the tree
    // left values, Root value, right values
    public List<int> InOrder()
    {
        List<int> items = new List<int>();

        this.InOrderRecursive(this._root, items);

        return items;
    }

    private void InOrderRecursive(BsNode? node, List<int> list)
    {
        if (node == null)
        {
            return;
        }
        else
        {
            this.InOrderRecursive(node.Left, list);
            list.Add(node.Value);
            this.InOrderRecursive(node.Right, list);
        }
    }

    // Create a list of values from the tree
    // left values, right values, Root value
    public List<int> PostOrder()
    {
        List<int> items = new List<int>();

        this.PostOrderRecursive(this._root, items);

        return items;
    }

    private void PostOrderRecursive(BsNode? node, List<int> list)
    {
        if (node == null)
        {
            return;
        }
        else
        {
            this.PostOrderRecursive(node.Left, list);
            this.PostOrderRecursive(node.Right, list);
            list.Add(node.Value);
        }
    }
}