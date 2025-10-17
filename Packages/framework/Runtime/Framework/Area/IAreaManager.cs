
namespace Framework.Area
{
    public interface IAreaManager
    {
        Area GetArea(string name);
        void AddArea(Area area);
        void RemoveArea(string name);
        void RemoveArea(Area area);
    }
}