namespace Common.Query.Dtos
{
    public abstract class BaseDto
    {
        public long Id { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
