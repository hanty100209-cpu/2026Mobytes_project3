using _KTH._02_Scripts.Data;

namespace _KTH._02_Scripts
{
    public interface ISaveable
    {
        string name { get; }

        void Save(SaveData data);
        void Load(SaveData data);
    }
}
