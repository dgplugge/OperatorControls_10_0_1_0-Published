Public Class TimingClass

    Declare Function QueryPerformanceCounter Lib "Kernel32" (ByRef X As Long) As Short
    Declare Function QueryPerformanceFrequency Lib "Kernel32" (ByRef X As Long) As Short

    Private Shared mTimeHash As New Hashtable
    Public Shared ReadOnly Property TimeHash As Hashtable
        Get
            Return mTimeHash
        End Get
    End Property

    Public Shared Sub AddTime(key, value)

        If mTimeHash.ContainsKey(key) Then
            mTimeHash(key) = value
        Else
            mTimeHash.Add(key, value)
        End If

    End Sub

    Private Shared Sub SampleTime()

        Dim Ctr1, Ctr2, Freq As Long
        Dim mElapseTime
        If QueryPerformanceCounter(Ctr1) Then   ' Begin timing.
            QueryPerformanceCounter(Ctr2)       ' Finish timing.
            QueryPerformanceFrequency(Freq)
            mElapseTime = (Ctr2 - Ctr1) / Freq
            AddTime("key", mElapseTime)
        End If

    End Sub

    Private Shared mStartHash As New Hashtable
    Public Shared ReadOnly Property StartHash As Hashtable
        Get
            Return mStartHash
        End Get
    End Property

    Public Shared Sub AddStart(key, value)

        If mStartHash.ContainsKey(key) Then
            mStartHash(key) = value
        Else
            mStartHash.Add(key, value)
        End If
    End Sub

    Public Shared Function StartTime(name) As Boolean

        Dim Ctr1 As Long
        StartTime = False
        If QueryPerformanceCounter(Ctr1) Then
            AddStart(name, Ctr1)
            StartTime = True
        End If

    End Function

    Public Shared Function StopTime(name) As Boolean

        StopTime = False
        Dim Ctr1, Ctr2, Freq As Long
        QueryPerformanceCounter(Ctr2)       ' Finish timing.
        QueryPerformanceFrequency(Freq)
        Dim tmp
        If StartHash.ContainsKey(name) Then
            Ctr1 = StartHash(name)
            tmp = (Ctr2 - Ctr1) / Freq
            AddTime(name, tmp)
            StopTime = True
        End If

    End Function

End Class
