namespace FancyDressHireSystem.Api.Agent;

///<summary>
///Remembers one user's last few chat messages (own arrays, no List)</summary>
public class ChatMemory
{
    private const int MaxMessages = 8;
    private readonly string[] _roles = new string[MaxMessages];
    private readonly string[] _texts = new string[MaxMessages];
    private int _count;

    public int Count => _count;

    ///<summary>Adds a message; if full, the oldest is pushed out</summary>
    public void Add(string role, string text)
    {
        if (_count == MaxMessages)
        {
            for (int i = 1; i < MaxMessages; i++)
            {
                _roles[i - 1] = _roles[i];
                _texts[i - 1] = _texts[i];
            }
            _count--;
        }
        _roles[_count] = role;
        _texts[_count] = text;
        _count++;
    }

    public string GetRole(int index) => _roles[index];
    public string GetText(int index) => _texts[index];
}