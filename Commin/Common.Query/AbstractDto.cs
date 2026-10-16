namespace Common.Query
{
    public abstract class AbstractDto
    {
        public long Id { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}