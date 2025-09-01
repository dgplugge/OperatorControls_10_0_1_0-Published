Imports System.IO

Public Class DateTrackerInfo

    Private mFullSpec As String
    Public ReadOnly Property FullSpec() As String
        Get
            Return mFullSpec
        End Get
    End Property

    Private mFullName = Nothing
    Public ReadOnly Property FullName() As String
        Get
            If mFullName Is Nothing Then mFullName = System.IO.Path.GetFileNameWithoutExtension(FullSpec)
            Return mFullName
        End Get
    End Property

    Private Sub ParseRunNum()

        mRunNum = 0
        Try
            If Rxxxxx.Substring(0, 1).ToLower = "r" Then
                If Long.TryParse(Rxxxxx.Substring(1, 5), mRunNum) Then

                End If
            End If

        Catch ex As Exception

        End Try

    End Sub

    Private mRunNum = Nothing
    Public ReadOnly Property RunNum() As Integer
        Get
            If mRunNum Is Nothing Then ParseRunNum()
            Return mRunNum
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            If mRxxxxx Is Nothing Then mRxxxxx = ExtractRunFromFullName()
            Return mRxxxxx
        End Get
    End Property

    Private mFullNameParts = Nothing
    Public ReadOnly Property FullNameParts() As String()
        Get
            If mFullNameParts Is Nothing Then mFullNameParts = FullName.ToString.Split("_")
            Return mFullNameParts
        End Get
    End Property

    Private mReservedFlag = Nothing
    Public ReadOnly Property ReservedFlag() As Boolean
        Get
            If mReservedFlag Is Nothing Then mReservedFlag = IsReserved()
            Return mReservedFlag
        End Get
    End Property

    Private mNciUser = Nothing
    Public ReadOnly Property NciUser() As String
        Get
            If mNciUser Is Nothing Then mNciUser = SpecParts(SpecParts.Count - 2)
            Return mNciUser
        End Get
    End Property


    Private mSpecParts = Nothing
    Public ReadOnly Property SpecParts() As String()
        Get
            If mSpecParts Is Nothing Then mSpecParts = FullSpec.ToString.Split("\")
            Return mSpecParts
        End Get
    End Property

    Private Function IsReserved() As Boolean

        If FullNameParts.Count = 1 Then Return False
        IsReserved = FullNameParts(FullNameParts.Count - 2).ToLower = "reserved"

    End Function

    Private Sub ParseDate()

        If FullNameParts.Count = 5 Then
            mRunDate = FullNameParts(1)
        Else
            mRunDate = File.GetCreationTime(FullSpec)
        End If

    End Sub

    Private mRunDate = Nothing
    Public ReadOnly Property RunDate() As DateTime
        Get
            If mRunDate Is Nothing Then ParseDate()
            Return mRunDate
        End Get
    End Property


    Private Function ExtractRunFromFullName() As String

        ExtractRunFromFullName = ""
        Try
            Dim run = FullNameParts(FullNameParts.Count - 1)
            run = FullNameParts(FullNameParts.Length - 1)
            If run.Length = 6 Then
                If (run.ToString.Substring(0, 1).ToUpper = "R") Then
                    ExtractRunFromFullName = run
                End If
            End If
        Catch ex As Exception

        End Try

    End Function
    Public Sub New(path As String)

        mFullSpec = path

    End Sub

End Class
