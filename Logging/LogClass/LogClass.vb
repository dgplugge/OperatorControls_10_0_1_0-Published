Imports System.IO

Public Class LogClass

    Private mLogName As String
    Public ReadOnly Property LogName() As String
        Get
            Return mLogName
        End Get
    End Property

    Private mMyAppPath = Nothing
    Public ReadOnly Property MyAppPath() As String
        Get
            If mMyAppPath Is Nothing Then
                If (System.Environment.GetEnvironmentVariable("APPDATA") Is Nothing) Then
                    If (System.Environment.GetEnvironmentVariable("USERPROFILE") Is Nothing) Then
                        mMyAppPath = My.Computer.FileSystem.CurrentDirectory
                    Else
                        mMyAppPath = System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("USERPROFILE"), "Application Data")
                    End If
                Else
                    mMyAppPath = System.Environment.GetEnvironmentVariable("APPDATA")
                End If
                mMyAppPath = System.IO.Path.Combine(mMyAppPath, "Flow Control")
            End If
            Return mMyAppPath
        End Get
    End Property

    Public ReadOnly Property CurrentTimeStamp() As String
        Get
            Return Format(Now(), "MMM dd yyyy hh mm")
        End Get
    End Property

    Private mMyFullFileSpec = Nothing
    Public ReadOnly Property MyFullFileSpec() As String
        Get
            If mMyFullFileSpec Is Nothing Then mMyFullFileSpec = System.IO.Path.Combine(MyAppPath, String.Format("{0}.log", LogName))
            Return mMyFullFileSpec
        End Get
    End Property

    Private mSW = Nothing
    Public ReadOnly Property SW() As StreamWriter
        Get
            If mSW Is Nothing Then
                mSW = New StreamWriter(MyFullFileSpec)
            End If
            Return mSW
        End Get
    End Property

    Private mSR = Nothing
    Public ReadOnly Property SR() As StreamReader
        Get
            If mSR Is Nothing Then
                mSR = New StreamReader(MyFullFileSpec)
            End If
            Return mSR
        End Get
    End Property

    Public Sub TimeStamp()

        SW.WriteLine(CurrentTimeStamp)

    End Sub

    Private mCurrentText As String
    Public ReadOnly Property CurrentText() As String
        Get
            SW.Close()
            mCurrentText = SR.ReadToEnd()
            SR.Close()
            mSW = Nothing
            Return mCurrentText
        End Get
    End Property

    Private mLoggingErrorFlag As Boolean = False
    Public ReadOnly Property LoggingErrorFlag() As Boolean
        Get
            Return mLoggingErrorFlag
        End Get
    End Property

    Private mErrorMessage As String = ""
    Public ReadOnly Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
    End Property

    ' dgp rev 9/15/2011 Email User
    Public Sub EmailLog()

        Dim objReport As New EmailReporting
        objReport.EmailText = CurrentText
        Try
            objReport.SendReport()

        Catch e As Exception
            mLoggingErrorFlag = True
            mErrorMessage = "** SMTP email failed to send!" + vbCrLf
            mErrorMessage += "** " & e.Message
        End Try

    End Sub

    Private mNewFlag = Nothing
    Public ReadOnly Property NewFlag() As Boolean
        Get
            Return mNewFlag
        End Get
    End Property

    Public Sub New(logname As String)

        mLogName = logname
        mNewFlag = System.IO.File.Exists(MyFullFileSpec)

    End Sub

    Public Sub LogText(p1 As String)

        SW.WriteLine(p1 + vbCrLf)

    End Sub

End Class
