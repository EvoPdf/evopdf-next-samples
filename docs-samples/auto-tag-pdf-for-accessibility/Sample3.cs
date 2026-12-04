pdfTagger.ImageAlternativeText = "Illustration";

// Tag the charts and the diagrams as figures
pdfTagger.DrawingsAsFigures = true;

// A text of its own for each chart
pdfTagger.ImageAlternativeTextProvider = figure =>
    figure.IsDrawing ? "Chart on page " + figure.PageNumber : null;
