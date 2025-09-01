
Public Class DataManipulation

    Private mDataArray As Double()
    Public ReadOnly Property DataArray As Double()
        Get
            Return mDataArray
        End Get
    End Property

    Sub New(p1 As Double())

        mDataArray = p1

    End Sub

    Private mHighBound As Integer = 1024
    Public Property HighBound() As Integer
        Get
            Return mHighBound
        End Get
        Set(ByVal value As Integer)
            mHighBound = value
        End Set
    End Property

    Private mLowBound As Integer = 0
    Public Property LowBound() As Integer
        Get
            Return mLowBound
        End Get
        Set(ByVal value As Integer)
            mLowBound = value
        End Set
    End Property

    Private mBuckets As Integer = 64
    Public Property Buckets() As Integer
        Get
            Return mBuckets
        End Get
        Set(ByVal value As Integer)
            mBuckets = value
        End Set
    End Property

    Function Histogram() As MathNet.Numerics.Statistics.Histogram

        Histogram = New MathNet.Numerics.Statistics.Histogram(DataArray, Buckets, LowBound, HighBound)

        'Dim info = New DebugLibrary.TestClass
        'info.DataArray = DataArray
        'info.Number = DataArray.Count
        'info.Number2 = DataArray.Count
        'Dim info2 = info.DataArray

    End Function

    Function Histogram(lo As Integer, hi As Integer) As MathNet.Numerics.Statistics.Histogram

        Histogram = New MathNet.Numerics.Statistics.Histogram(DataArray, Buckets, lo, hi)

    End Function

End Class
