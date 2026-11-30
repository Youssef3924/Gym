using Gym.Entities.Enums;

namespace Gym.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
        public Speciality Speciality { get; set; }
        #region RelationShips
        public ICollection<Session>? Sessions { get; set; } =new HashSet<Session>();
        #endregion
    }
}
