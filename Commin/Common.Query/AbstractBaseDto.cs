namespace Common.Query
{
    public abstract class AbstractBaseDto
    {
        public long Id { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}