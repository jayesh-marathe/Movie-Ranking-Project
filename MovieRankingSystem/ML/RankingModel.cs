using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using Microsoft.ML.Trainers.LightGbm;
using Microsoft.ML.Trainers.FastTree;
using MovieRankingSystem.Models;
using System.Collections.Generic;
using System.Linq;
namespace MovieRankingSystem.ML
{
    public class RankingService
    {
        private readonly MLContext _mlContext = new MLContext(seed: 1);
        public ITransformer TrainPointwise(List<MovieFeatures> data)
        {
            var trainData = _mlContext.Data.LoadFromEnumerable(data);
            var pipeline = _mlContext.Transforms.CopyColumns("Label", nameof(MovieFeatures.Label))
                .Append(_mlContext.Transforms.Concatenate("Features", 
                    nameof(MovieFeatures.GenreMatch), 
                    nameof(MovieFeatures.AvgRating), 
                    nameof(MovieFeatures.Popularity)))
                .Append(_mlContext.Regression.Trainers.LightGbm());
            return pipeline.Fit(trainData);
        }
        public ITransformer? TrainPairwise(List<MovieFeatures> data)
        {
            if (data == null || data.Count == 0) return null;
            var trainData = _mlContext.Data.LoadFromEnumerable(data);
            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("Label", nameof(MovieFeatures.Label))
                .Append(_mlContext.Transforms.Conversion.MapValueToKey("GroupId", nameof(MovieFeatures.GroupId)))
                .Append(_mlContext.Transforms.Concatenate("Features", 
                    nameof(MovieFeatures.GenreMatch), 
                    nameof(MovieFeatures.AvgRating), 
                    nameof(MovieFeatures.Popularity)))
                .Append(_mlContext.Ranking.Trainers.FastTree(new FastTreeRankingTrainer.Options
                {
                    LabelColumnName = "Label",
                    FeatureColumnName = "Features",
                    RowGroupColumnName = "GroupId",
                    MinimumExampleCountPerLeaf = 1
                }));
            return pipeline.Fit(trainData);
        }
        public ITransformer TrainListwise(List<MovieFeatures> data)
        {
            var trainData = _mlContext.Data.LoadFromEnumerable(data);
            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("Label", nameof(MovieFeatures.Label))
                .Append(_mlContext.Transforms.Conversion.MapValueToKey("GroupId", nameof(MovieFeatures.GroupId)))
                .Append(_mlContext.Transforms.Concatenate("Features", 
                    nameof(MovieFeatures.GenreMatch), 
                    nameof(MovieFeatures.AvgRating), 
                    nameof(MovieFeatures.Popularity)))
                .Append(_mlContext.Ranking.Trainers.FastTree(new FastTreeRankingTrainer.Options
                {
                    LabelColumnName = "Label",
                    FeatureColumnName = "Features",
                    RowGroupColumnName = "GroupId",
                    MinimumExampleCountPerLeaf = 1,
                    LearningRate = 0.1,
                    NumberOfTrees = 100
                }));
            return pipeline.Fit(trainData);
        }
        public List<MovieRankingResult> GetRankings(ITransformer? model, List<MovieFeatures> data)
        {
            if (model == null || data == null || data.Count == 0) return new List<MovieRankingResult>();
            var testData = _mlContext.Data.LoadFromEnumerable(data);
            var predictions = model.Transform(testData);
            var results = _mlContext.Data.CreateEnumerable<Prediction>(predictions, reuseRowObject: false).ToList();
            var ranked = data.Zip(results, (feat, pred) => new MovieRankingResult
            {
                MovieId = feat.MovieId,
                Score = pred.Score
            }).OrderByDescending(x => x.Score).ToList();
            return ranked;
        }
        public RankingMetrics CalculateMetrics(List<MovieFeatures> groundTruth, List<MovieRankingResult> predictions)
        {
            double dcg = 0;
            var sortedGroundTruth = groundTruth.OrderByDescending(x => x.Label).ToList();
            for (int i = 0; i < predictions.Count; i++)
            {
                var movie = groundTruth.First(x => x.MovieId == predictions[i].MovieId);
                dcg += (Math.Pow(2, movie.Label) - 1) / Math.Log2(i + 2);
            }
            double idcg = 0;
            for (int i = 0; i < sortedGroundTruth.Count; i++)
            {
                idcg += (Math.Pow(2, sortedGroundTruth[i].Label) - 1) / Math.Log2(i + 2);
            }
            double ndcg = idcg > 0 ? dcg / idcg : 0;
            double ap = 0;
            int relevantCount = 0;
            for (int i = 0; i < predictions.Count; i++)
            {
                var movie = groundTruth.First(x => x.MovieId == predictions[i].MovieId);
                if (movie.Label >= 2) 
                {
                    relevantCount++;
                    ap += (double)relevantCount / (i + 1);
                }
            }
            double map = relevantCount > 0 ? ap / groundTruth.Count(x => x.Label >= 2) : 0;
            return new RankingMetrics { NDCG = ndcg, MAP = map };
        }
    }
    public class MovieRankingResult
    {
        public int MovieId { get; set; }
        public float Score { get; set; }
    }
    public class RankingMetrics
    {
        public double NDCG { get; set; }
        public double MAP { get; set; }
    }
}


