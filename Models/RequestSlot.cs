namespace HouseofTutorAPI.Models
{
    public class RequestSlot
    {
        public int RequestSlotId { get; set; }

        public int RequestId { get; set; }

        public string Day { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public DateTime? CreatedDate { get; set; }

    }
}
