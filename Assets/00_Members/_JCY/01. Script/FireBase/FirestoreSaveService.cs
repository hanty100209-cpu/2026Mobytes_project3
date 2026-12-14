using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Firestore;
using _KTH._02_Scripts.Data;  

public class FirestoreSaveService
{
    // 싱글톤
    private static FirestoreSaveService _instance;
    public static FirestoreSaveService Instance => _instance ??= new FirestoreSaveService();
    private FirestoreSaveService() { }

    private const string Collection = "users";
    private const string Field = "SaveJson";

    public SaveData Current { get; private set; } = new SaveData();

    private FirebaseFirestore Db => FirebaseFirestore.DefaultInstance;
    private FirebaseUser User => FirebaseAuth.DefaultInstance.CurrentUser;

    public bool IsLoggedIn => User != null;


    private DocumentReference Doc =>
        Db.Collection(Collection).Document(FirebaseAuth.DefaultInstance.CurrentUser.UserId);

    public async Task SaveAsync(SaveData data)
    {
        var map = new Dictionary<string, object> { { Field, data.ToJson() } };
        await Doc.SetAsync(map, SetOptions.MergeAll);
    }

    // 계정 삭제 시 서버 세이브 문서를 지움 (로그인 상태에서만 가능하므로 Auth 계정 삭제보다 먼저 호출)
    public async Task DeleteAsync()
    {
        if (!IsLoggedIn) return;
        await Doc.DeleteAsync();
    }

    public async Task<SaveData> LoadAsync()
    {
        DocumentSnapshot snap = await Doc.GetSnapshotAsync();

        return (snap.Exists && snap.TryGetValue(Field, out string json))
            ? SaveData.FromJson(json) ?? new SaveData()
            : new SaveData();
    }
}