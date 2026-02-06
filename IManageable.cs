namespace VendingManagementSystem
{
    public interface IManageable
    {
        void Add();
        void Remove();
        void Update(int newQuantity);
    }
}