Public Class DivaRestoreTimer


    Private mCurrentSize As Integer = 0
    Public ReadOnly Property CurrentSize() As Integer
        Get
            Return mCurrentSize
        End Get
    End Property

    Private mTotalSize As Integer
    Public ReadOnly Property TotalSize() As Integer
        Get
            Return mTotalSize
        End Get
    End Property

    Private mStartTime As DateTime
    Public ReadOnly Property StartTime() As DateTime
        Get
            Return mStartTime
        End Get
    End Property
    Private mCurrentTime As DateTime
    Public ReadOnly Property CurrentTime() As DateTime
        Get
            Return mCurrentTime
        End Get
    End Property

    Private mTimeSpan As TimeSpan
    Public ReadOnly Property TimeSpan() As TimeSpan
        Get
            Return mTimeSpan
        End Get
    End Property

    Private mCurrentMinutes As Integer
    Public ReadOnly Property CurrentMinutes() As Integer
        Get
            Return mCurrentMinutes
        End Get
    End Property

    Private mCurrentSeconds As Integer
    Public ReadOnly Property CurrentSeconds() As Integer
        Get
            Return mCurrentSeconds
        End Get
    End Property

    Private mEstimatedMinutes As Integer
    Public ReadOnly Property EstimatedMinutes() As Integer
        Get
            Return mEstimatedMinutes
        End Get
    End Property

    Private mEstimatedSeconds As Integer
    Public ReadOnly Property EstimatedSeconds() As Integer
        Get
            Return mEstimatedSeconds
        End Get
    End Property

    Private mRemainingMinutes As Integer
    Public ReadOnly Property RemainingMinutes() As Integer
        Get
            Return mRemainingMinutes
        End Get
    End Property

    Private mRemainingSeconds As Integer
    Public ReadOnly Property RemainingSeconds() As Integer
        Get
            Return mRemainingSeconds
        End Get
    End Property

    Public Sub New(sz As Integer)

        mTotalSize = sz
        mStartTime = Now

    End Sub

    Private mTransferRate As Double
    Public ReadOnly Property TransferRate() As Double
        Get
            Return mTransferRate
        End Get
    End Property

    Public Sub CurrentInterval(sz As Integer)

        mCurrentSize += sz
        mCurrentTime = Now
        mTimeSpan = CurrentTime - StartTime

        mCurrentSeconds = TimeSpan.TotalSeconds
        mTransferRate = (CDbl(CurrentSize) / 100.0) / CDbl(CurrentSeconds)

        mEstimatedSeconds = CurrentSeconds * TotalSize / CurrentSize
        mRemainingSeconds = mEstimatedSeconds - mCurrentSeconds

        mEstimatedMinutes = Math.Floor(mEstimatedSeconds / 60)
        mRemainingMinutes = Math.Floor(mRemainingSeconds / 60)
        mCurrentMinutes = Math.Floor(mCurrentSeconds / 60)

        mRemainingSeconds = mRemainingSeconds Mod 60
        mEstimatedSeconds = mEstimatedSeconds Mod 60
        mCurrentSeconds = mCurrentSeconds Mod 60

    End Sub

End Class
