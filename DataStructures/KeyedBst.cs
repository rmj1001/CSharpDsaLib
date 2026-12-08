namespace CSharpDsaLib.DataStructures;

public class KeyedBsNode<TK, TV> where TK: IComparable<TK>
{
    public TK Key;
    public TV Value;
    public KeyedBsNode<TK, TV>? Left;
    public KeyedBsNode<TK, TV>? Right;

    // ReSharper disable once ConvertToPrimaryConstructor
    public KeyedBsNode(TK key, TV value, KeyedBsNode<TK, TV>? left = null, KeyedBsNode<TK, TV>? right = null)
    {
        this.Key = key;
        this.Value = value;
        this.Left = left;
        this.Right = right;
    }

    public bool GreaterThan(TK other)
    {
        return this.Key.CompareTo(other) > 0;
    }

    public bool LessThan(TK other)
    {
        return this.Key.CompareTo(other) < 0;
    }

    public bool EqualTo(TK other)
    {
        return this.Key.CompareTo(other) == 0;
    }

    public bool IsLeaf()
    {
        return this.Left == null && this.Right == null;
    }

    public bool HasChildren()
    {
        return !this.IsLeaf();
    }

    public Vector<KeyedBsNode<TK, TV>> Children()
    {
        var nodes = new Vector<KeyedBsNode<TK, TV>>();
        
        if (this.Left != null) nodes.Append(this.Left);
        if (this.Right != null) nodes.Append(this.Right);

        return nodes;
    }

    public Tuple<TK, TV> Data()
    {
        return new Tuple<TK, TV>(this.Key, this.Value);
    }
}

public class KeyedBsTree<TK, TV> where TK: IComparable<TK>
{
    private KeyedBsNode<TK, TV>? _root;

    // ReSharper disable once ConvertToPrimaryConstructor
    public KeyedBsTree(KeyedBsNode<TK, TV>? root = null)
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
    public KeyedBsNode<TK, TV> Insert(TK key, TV value)
    {
        var result = InsertRecursive(this._root, key, value);

        if (this._root == null)
        {
            this._root = result;
        }

        return result;
    }

    private static KeyedBsNode<TK, TV> InsertRecursive(KeyedBsNode<TK, TV>? node, TK key, TV value)
    {
        if (node == null)
        {
            return new KeyedBsNode<TK, TV>(key, value);
        }

        if (node.EqualTo(key))
        {
            return node;
        }

        //else if (value < node.Value)
        else if (node.GreaterThan(key))
        {
            node.Left = InsertRecursive(node.Left, key, value);
        }

        else if (node.LessThan(key))
        {
            node.Right = InsertRecursive(node.Right, key, value);
        }

        return node;
    }

    // Determine if a value is present in the tree
    public bool HasKey(TK key)
    {
        return this.HasKeyRecursive(this._root, key);
    }

    private bool HasKeyRecursive(KeyedBsNode<TK, TV>? node, TK key)
    {
        if (node == null)
        {
            return false;
        }

        if (node.EqualTo(key))
        {
            return true;
        }

        if (node.GreaterThan(key))
        {
            return this.HasKeyRecursive(node.Left, key);
        }

        if (node.LessThan(key))
        {
            return this.HasKeyRecursive(node.Right, key);
        }

        return false;
    }

    // Get a node from the tree if it contains the value
    public KeyedBsNode<TK, TV>? GetNode(TK key)
    {
        return this.GetNodeRecursive(this._root, key);
    }

    private KeyedBsNode<TK, TV>? GetNodeRecursive(KeyedBsNode<TK, TV>? node, TK key)
    {
        if (node == null)
        {
            return null;
        }

        if (node.EqualTo(key))
        {
            return node;
        }

        if (node.GreaterThan(key))
        {
            return this.GetNodeRecursive(node.Left, key);
        }

        if (node.LessThan(key))
        {
            return this.GetNodeRecursive(node.Right, key);
        }

        return null;
    }

    // Remove a node from the tree with the value while
    // preserving its descendant nodes (nodes on left/right
    // from the deleted node)
    public void Delete(TK key)
    {
        this._root = this.DeleteRecursive(this._root, key);
    }

    private KeyedBsNode<TK, TV>? DeleteRecursive(KeyedBsNode<TK, TV>? node, TK key)
    {
        if (node == null)
        {
            return null;
        }

        if (node.GreaterThan(key))
        {
            node.Left = this.DeleteRecursive(node.Left, key);
        }

        else if (node.LessThan(key))
        {
            node.Right = this.DeleteRecursive(node.Right, key);
        }

        else
        {
            if (node.Left == null)
            {
                KeyedBsNode<TK, TV>? temp = node.Right;
                node = null;
                return temp;
            }

            else if (node.Right == null)
            {
                KeyedBsNode<TK, TV>? temp = node.Left;
                node = null;
                return temp;
            }

            TK? minimum = this.MinimumKey(node.Right);

            if (minimum == null)
            {
                return node;
            }
            else
            {
                TV? value = this.GetNode(minimum)!.Value;
             
                node.Key = minimum;
                node.Value = value;
                node.Right = this.DeleteRecursive(node.Right, node.Key);
            }
        }

        return node;
    }

    // Get the left-most value from a node
    // in the tree
    private TK? MinimumKey(KeyedBsNode<TK, TV>? node = null)
    {
        if (node == null)
        {
            if (this._root == null)
            {
                return default(TK);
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

        return node.Key;
    }

    // Create a list of values from the tree
    // Root value, left values, right values
    public Vector<TK> PreOrder()
    {
        var items = new Vector<TK>();
        
        this.PreOrderRecursive(this._root, items);

        return items;
    }

    private void PreOrderRecursive(KeyedBsNode<TK, TV>? node, Vector<TK> list)
    {
        if (node == null)
        {
            return;
        }
        else
        {
            list.Append(node.Key);
            this.PreOrderRecursive(node.Left, list);
            this.PreOrderRecursive(node.Right, list);
        }
    }

    // Create a list of values from the tree
    // left values, Root value, right values
    public Vector<TK> InOrder()
    {
        Vector<TK> items = new Vector<TK>();

        this.InOrderRecursive(this._root, items);

        return items;
    }

    private void InOrderRecursive(KeyedBsNode<TK, TV>? node, Vector<TK> list)
    {
        if (node == null)
        {
            return;
        }
        else
        {
            this.InOrderRecursive(node.Left, list);
            list.Append(node.Key);
            this.InOrderRecursive(node.Right, list);
        }
    }

    // Create a list of values from the tree
    // left values, right values, Root value
    public Vector<TK> PostOrder()
    {
        Vector<TK> items = new Vector<TK>();

        this.PostOrderRecursive(this._root, items);

        return items;
    }

    private void PostOrderRecursive(KeyedBsNode<TK, TV>? node, Vector<TK> list)
    {
        if (node == null)
        {
            return;
        }
        else
        {
            this.PostOrderRecursive(node.Left, list);
            this.PostOrderRecursive(node.Right, list);
            list.Append(node.Key);
        }
    }
}
