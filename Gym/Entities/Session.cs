using System.Drawing;

namespace Gym.Entities
{
    public class Session:BaseEntity
    {
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        #region RelationShips
        public int TrainerID { get; set; }
        public Trainer Trainer { get; set; } = default!;
        #endregion
    }
}
