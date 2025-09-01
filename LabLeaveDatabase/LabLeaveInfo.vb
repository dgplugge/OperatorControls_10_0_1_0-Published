Public Class LabLeaveInfo

    Public Sub New(usr As String, dat As DateTime, timein As DateTime, timeout As DateTime,
                   AllFlag As Boolean, Multiflag As Boolean,
                   first As DateTime, DayCnt As Int16, desc As String)

        mUsername = usr
        mLeaveDate = dat
        mTimeIn = timein
        mTimeOut = timeout
        mAllDayFlag = AllFlag
        mMultiDayFlag = Multiflag
        mFirstDate = first
        mDayCount = DayCnt
        mDescription = desc

    End Sub

    Public Sub New()

    End Sub

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mLeaveDate As DateTime
    Public ReadOnly Property LeaveDate() As DateTime
        Get
            Return mLeaveDate
        End Get
    End Property

    Private mTimeIn As DateTime
    Public ReadOnly Property TimeIn() As DateTime
        Get
            Return mTimeIn
        End Get
    End Property

    Private mTimeOut As DateTime
    Public ReadOnly Property TimeOut() As DateTime
        Get
            Return mTimeOut
        End Get
    End Property

    Private mAllDayFlag As Boolean
    Public ReadOnly Property AllDayFlag() As Boolean
        Get
            Return mAllDayFlag
        End Get
    End Property

    Private mMultiDayFlag As Boolean
    Public ReadOnly Property MultiDayFlag() As Boolean
        Get
            Return mMultiDayFlag
        End Get
    End Property

    Private mFirstDate As DateTime
    Public ReadOnly Property FirstDate() As DateTime
        Get
            Return mFirstDate
        End Get
    End Property

    Private mDayCount As Integer
    Public ReadOnly Property DayCount() As Integer
        Get
            Return mDayCount
        End Get
    End Property

    Private mDescription As String
    Public ReadOnly Property Description() As String
        Get
            Return mDescription
        End Get
    End Property


End Class
