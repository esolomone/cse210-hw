class Scripture
{
    private Reference _reference;
    private List<Word> _text;
    public Scripture(Reference reference, string text)
    {
        _reference = reference; 
        _text = new List<Word>();

        string[] textArray = text.Split(' ');
        foreach (string i in textArray)
        {
            Word word = new Word(i);
            _text.Add(word);
        }
    }
    public string GetScripture()
    {
        string displayText = _reference.GetReference();

        foreach (Word i in _text)
        {
            displayText += i.GetWord() + " ";
        }
        return displayText;
    }

}