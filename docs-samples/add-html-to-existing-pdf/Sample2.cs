PdfHtmlElement narrowElement = new PdfHtmlElement("<p style='font-size:12px'>Text at the size given in CSS</p>", null)
{
    X = 0,
    Y = crtYPos,
    Width = 200,
    // The HTML is laid out in a 200 points wide window, without scaling
    LayoutAtElementWidth = true
};
