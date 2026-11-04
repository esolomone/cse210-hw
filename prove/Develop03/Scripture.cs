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
    public void HideWords(int amount)
    {
        Random r = new Random();
        for (int i = 0; i < amount; i++ )
        {
            int removeWord = r.Next(_text.Count);
        
            if(_text[removeWord].IsHidden() == true && FullyHidden() == false)
            {
                amount ++;
            }
            else
            {
                _text[removeWord].Hide();
            }
        }


    }
    public bool FullyHidden()
    {
        int hiddenWords = 0;
        foreach (Word word in _text)
        {
            if (word.IsHidden())
            {
                hiddenWords ++;
            }
        }
        if (hiddenWords == _text.Count)
        {
            return true;
        }
        else
        {
            return false;
        }
    }


}