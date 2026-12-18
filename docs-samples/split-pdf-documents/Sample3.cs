List<byte[]> chapters = await pdfSplit.SplitByPageRangesAsync(new[] { "1-2", "3-5", "6-" }, cancellationToken);
