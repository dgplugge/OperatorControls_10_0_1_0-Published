Public Class OrmSoftwareRecord

    Private mComputerName As String
    Public ReadOnly Property ComputerName() As String
        Get
            Return mComputerName
        End Get
    End Property

    Private mAssemblyName As String
    Public ReadOnly Property AssemblyName() As String
        Get
            Return mAssemblyName
        End Get
    End Property
    Private mNihUser As String
    Public ReadOnly Property NihUser() As String
        Get
            Return mNihUser
        End Get
    End Property
    Private mRoutineName As String
    Public ReadOnly Property RoutineName() As String
        Get
            Return mRoutineName
        End Get
    End Property

    Private mFinishTimeStamp = Nothing
    Public ReadOnly Property FinishTimeStamp() As DateTime
        Get
            If mFinishTimeStamp Is Nothing Then mFinishTimeStamp = Now
            Return mFinishTimeStamp
        End Get
    End Property

    Private mStartTimeStamp As DateTime
    Public ReadOnly Property StartTimeStamp() As DateTime
        Get
            Return mStartTimeStamp
        End Get
    End Property


    Public Sub New(routine As String, assembly As String)

        mRoutineName = routine
        mStartTimeStamp = Now()
        mAssemblyName = assembly
        mNihUser = Environment.UserName
        mComputerName = Environment.MachineName

    End Sub

    Public Sub New(routine As String, assembly As String, startTimeStamp As DateTime)

        mRoutineName = routine
        mStartTimeStamp = startTimeStamp
        mAssemblyName = assembly
        mNihUser = Environment.UserName
        mComputerName = Environment.MachineName

    End Sub

End Class
