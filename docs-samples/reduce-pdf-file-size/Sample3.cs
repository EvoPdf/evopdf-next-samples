PdfOptimizationResult result = optimizer.Result;
long savedBytes = result.OriginalSize - result.OptimizedSize;

Console.WriteLine("{0} bytes saved, {1} duplicates merged, {2} streams compressed",
    savedBytes, result.DuplicatesMerged, result.StreamsCompressed);
