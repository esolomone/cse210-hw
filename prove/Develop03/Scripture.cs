class Scripture
{
    private List<Word> _words;

    // TODO add scripture reference 
    public Scripture (string bookName, int chapter, int verse, string text)
    {
        
    }

    public Scripture (string bookName, int chapter, int startVerse, int endVerse, string text)
    {
        //TODO 
        _words = ConvertToWordList(text);
    }

    public void ShowScripture()
    {
        foreach(Word word in _words)
        {
            word.Display();
        }
    }

    // TODO add constructor for sciptureReference

    //*********************************************************
    private List<Word> ConvertToWordList(string text)
    {
        List<Word> tempWordList = new List<Word>();
        string[] tempWords = text.Split(' ');
        foreach(string w in tempWords)
        {
            Word tempWord = new Word(w);
            tempWordList.Add(tempWord);

        }
        return tempWordList;
    }
}