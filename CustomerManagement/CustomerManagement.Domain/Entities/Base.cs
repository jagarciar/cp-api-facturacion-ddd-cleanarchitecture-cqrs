
namespace CustomerManagement.Domain.Entities
{
    public class Base
    {
        public Guid Id { get; private set; }

        public Base()
        {
            this.Id = Guid.CreateVersion7();
        }
    }
}
