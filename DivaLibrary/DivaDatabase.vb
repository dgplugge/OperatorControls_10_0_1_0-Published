' dgp rev 11/7/2011
Public Class DivaDatabase

    Private Shared mCurExper As DivaExper
    Public Shared Property CurExper As DivaExper
        Get
            Return mCurExper
        End Get
        Set(ByVal value As DivaExper)
            mCurExper = value
        End Set
    End Property

End Class
