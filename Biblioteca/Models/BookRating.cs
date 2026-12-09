using Microsoft.ML.Data;

public class BookRating
{
    [LoadColumn(0)]
    public int UserId { get; set; }

    [LoadColumn(1)]
    public int BookId { get; set; }

    [LoadColumn(2)]
    public float Label { get; set; }
}

public class BookRatingPrediction
{
    public float Score { get; set; }
}