Imports UglyToad.PdfPig
Imports UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor

Public Class PdfTests
    Public Sub TestPdf1()

        Dim PdfFile = "C:\Users\plugged\Downloads\BDFACSDivaSoftwareReferenceManual.pdf"
        Try
            Dim pdf = PdfDocument.Open(PdfFile)

            For Each page In pdf.GetPages()

                Try
                    ' Either extract based on order in the underlying document with newlines And spaces.
                    Dim Text = ContentOrderTextExtractor.GetText(page)

                    ' Or based on grouping letters into words.
                    Dim otherText = String.Join(" ", page.GetWords())

                    ' Or the raw text of the page's content stream.
                    Dim rawText = page.Text

                Catch ex As Exception

                End Try
            Next
        Catch ex As Exception

        End Try


    End Sub

End Class
