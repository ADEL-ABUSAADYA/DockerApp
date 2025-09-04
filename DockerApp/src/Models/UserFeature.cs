using DockerApp.src.Common.Data.Enums;

namespace DockerApp.src.Models
{
    public class UserFeature : BaseModel
    { 
        public Guid UserID { get; set; }
        public User user { get; set; }
        public Feature Feature { get; set; }
    }
}
