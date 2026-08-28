//IndexItem.cs
namespace School
{
    public class IndexItem
    {
        public int id;
        public string value;
        public IndexItem(int id, string value)
        {
            this.id = id;
            this.value = value;
        }
        public override string ToString()
        {
            return value;
        }
    }

    public class FormatIndexItem : IndexItem
    {
        public FormatIndexItem(int id, string value) : base(id, value)
        {
        }
        public override string ToString()
        {
            if (id > 0) return $"{value} ({id})";
            return value;
        }
        public string getValue()
        {
            return value;
        }
    }

    public class ExtraIndexItem : IndexItem
    {
        public string extra;
        public ExtraIndexItem(int id, string value, string extra) : base(id, value)
        {
            this.extra = extra;
        }
        public override string ToString()
        {
            return $"{value}, {extra}";
        }
    }
}
