
// Get the number letters frequency 
string str2 = "successfully";
char _char = str2.First();
int _count = 0;

Dictionary<char, int> _frequency = new Dictionary<char, int>();

foreach (var item in str2)
{
    _char = item;
    foreach (var item2 in str2)
    {
        if (_char == item2)
        {
            _count++;
        }
    }
    _frequency[_char] = _count;
    _count = 0;
}

foreach (var item in _frequency)
{
    Console.WriteLine($"The letter {item.Key} repeated {item.Value}");
}