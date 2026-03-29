using Microsoft.ML;
using ForumModerationApp.Models;
using System;
using System.IO;

namespace ForumModerationApp.Services
{
    public class ModerationModelService
    {
        private readonly MLContext mlContext;
        private ITransformer trainedModel;
        private PredictionEngine<ModerationPredictionInput, ModerationPredictionOutput> predictionEngine;

        public ModerationModelService()
        {
            mlContext = new MLContext();
            TrainModel(); 
            //tuk stroq putq do csv data faila 
        }

        private void TrainModel()
        {
            string dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "comments-dataset.csv");

            IDataView dataView = mlContext.Data.LoadFromTextFile<ModerationPredictionInput>(
                path: dataPath,
                hasHeader: true,
                separatorChar: ',');

         //da napravq pipeline za da se trenira modela 
         var pipeline = mlContext.Transforms.Text.FeaturizeText(                                                 //teksta se preobrazuva v chisla koito modela moje da razbere
                                outputColumnName: "Features",
                                inputColumnName: nameof(ModerationPredictionInput.Text))
                           .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                                labelColumnName: nameof(ModerationPredictionInput.Label),
                                featureColumnName: "Features"));

            trainedModel = pipeline.Fit(dataView);

            predictionEngine = mlContext.Model.CreatePredictionEngine<ModerationPredictionInput, ModerationPredictionOutput>(trainedModel);
        }

        public ModerationPredictionOutput Predict(string text)
        {
            var input = new ModerationPredictionInput
            {
                Text = text,
                Label = false
            };

            return predictionEngine.Predict(input);
            //polzvame modela za da predskazeme dali daden komentar e toksichen ili ne, vklucuvajki i verojatnosta i score-to.
        }
    }
}



//true e za normalni komentari, false e za toksichni komentari. Modela se trenira da razlikuva mejdu tezi dva vida komentari i posle se koristi za predskazvane na novite komentari.