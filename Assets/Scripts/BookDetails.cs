[System.Serializable]
public class BookDetails
{
    public string title;
    public string author;
    public string genre; // Matches API "genre"
    public string published_year;
    public string subtitle;
}

[System.Serializable]
public class ApiResponse
{
    public BookDetails data;
    public bool success;
}