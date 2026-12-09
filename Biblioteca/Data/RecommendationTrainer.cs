using Microsoft.ML;
using Microsoft.ML.Trainers;

namespace Biblioteca.Data;

public static class RecommendationTrainer
{
    public static void Train(string csvPath, string modelPath)
    {
        if (File.Exists(modelPath))
            return;

        var ml = new MLContext(seed: 7);

        var data = ml.Data.LoadFromTextFile<BookRating>(
            csvPath,
            hasHeader: true,
            separatorChar: ',');

        var pipeline = ml.Transforms.Conversion
            .MapValueToKey("UserIdEncoded", "UserId")
            .Append(ml.Transforms.Conversion
                .MapValueToKey("BookIdEncoded", "BookId"))
            .Append(ml.Recommendation().Trainers
                .MatrixFactorization(
                    new MatrixFactorizationTrainer.Options
                    {
                        MatrixColumnIndexColumnName =
                            "UserIdEncoded",
                        MatrixRowIndexColumnName =
                            "BookIdEncoded",
                        LabelColumnName = "Label",
                        NumberOfIterations = 20,
                        ApproximationRank = 16
                    }));

        var model = pipeline.Fit(data);

        ml.Model.Save(model, data.Schema, modelPath);

        Console.WriteLine("Model ML.NET antrenat cu succes!");
    }
}