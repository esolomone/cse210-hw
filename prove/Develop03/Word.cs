class Word
{
    private string _word;
    private bool _hidden;

    public Word (string word)
    {
        _word = word;
    }

    public void Hide()
    {
        _hidden = true;

    }
    public void Show()
    {
        _hidden = false;
    }
    public string GetWord()
    {
        if (_hidden)
        {
            string hiddenWord = new string('_', _word.Length);
            return hiddenWord;
        }
        else
        {
            return _word;
        }
    }
    public bool IsHidden()
    {
        return _hidden;
    }

}