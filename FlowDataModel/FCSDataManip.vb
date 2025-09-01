Imports MathNet

Public Class FCSDataManip

    Private mHistogram
    Private mHistReso = 1024
    Public ReadOnly Property HistReso As Integer
        Get
            Return mHistReso
        End Get
    End Property
    Private mFactor


    Private mCurData

    ' dgp rev 4/1/2010 Create a histogram from parameter data
    Private Function CalcHisto(ByVal ParIdx) As Numerics.Statistics.Histogram

        Dim hist = New Numerics.Statistics.Histogram
        Try
            mCurData = FCSFile.Data.Parameter(ParIdx)
            hist = New Numerics.Statistics.Histogram(mCurData, 1025, -1.0, 1023.0)
        Catch ex As Exception

        End Try
        Return hist

    End Function

    ' dgp rev 4/15/2010
    Private Function ReadHistogram(ByVal idx)

        If mHistogram Is Nothing Then mHistogram = New Hashtable
        If mHistogram.ContainsKey(CStr(idx)) Then
            mHistogram(CStr(idx)) = CalcHisto(idx)
        Else
            mHistogram.Add(CStr(idx), CalcHisto(idx))
        End If
        Return mHistogram(CStr(idx))

    End Function

    ' dgp rev 4/15/2010
    Public ReadOnly Property Histogram(ByVal idx As UInt16)
        Get
            If mHistogram Is Nothing Then Return ReadHistogram(idx)
            If mHistogram.ContainsKey(CStr(idx)) Then Return mHistogram(CStr(idx))
            Return ReadHistogram(idx)
        End Get
    End Property

    Private mFCSFile As FCSFile
    Public ReadOnly Property FCSFile As FCSFile
        Get
            Return mFCSFile
        End Get
    End Property
    Public Sub New(fcsfile As FCSFile)

        mFCSFile = fcsfile

    End Sub

End Class
