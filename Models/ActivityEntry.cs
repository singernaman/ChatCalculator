namespace ChatCalculator.Models
{
    public class ActivityEntry
    {
        public string UserName { get; set; } = null!;
        public string Expression { get; set; } = null!;
        public int Result { get; set; }
        public string ResultWords { get; set; } = null!;
        public DateTime Timestamp { get; set; }
    }
}
