Imports System.IO

Public Class FullDivaTable

    Private mFcsUser = Nothing
    Public ReadOnly Property FcsUser() As String
        Get
            If mFcsUser Is Nothing Then
                Dim parent = System.IO.Directory.GetParent(DivaPath)
                mFcsUser = parent.Name
            End If
            Return mFcsUser
        End Get
    End Property

    Private mRxxxxx As String = ""
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mCytometer As String = ""
    Public ReadOnly Property Cytometer() As String
        Get
            Return mCytometer
        End Get
    End Property

    Private mDivaYear As String = ""
    Public ReadOnly Property DivaYear() As String
        Get
            Return mDivaYear
        End Get
    End Property

    Private mRunNumber As Integer = 0
    Public ReadOnly Property RunNumber() As Integer
        Get
            Return mRunNumber
        End Get
    End Property

    Private mDivaYYYYMMDD As String = ""
    Public ReadOnly Property DivaYYYYMMDD() As String
        Get
            Return mDivaYYYYMMDD
        End Get
    End Property

    Private mRunDate = Nothing
    Public ReadOnly Property RunDate() As DateTime
        Get
            If mRunDate Is Nothing Then mRunDate = System.IO.Directory.GetCreationTime(DivaPath)
            Return mRunDate
        End Get
    End Property

    Private mDivaPath As String
    Public ReadOnly Property DivaPath() As String
        Get
            Return mDivaPath
        End Get
    End Property

    Public Shared Function ConvertRun(ByVal run As String) As Integer

        Try
            ConvertRun = CInt(run.ToUpper.Replace("R", ""))
        Catch ex As Exception
            Return 0
        End Try

    End Function

    Private mValidFormat1 As Boolean = False
    Public ReadOnly Property ValidFormat1() As Boolean
        Get
            Return mValidFormat1
        End Get
    End Property

    Public Sub New(path As String)

        mDivaPath = path
        Try
            Dim namearr = path.Split("\")
            If namearr.Count > 5 Then
                Dim testnum = ConvertRun(namearr(namearr.Length - 1))
                If Not testnum = 0 Then
                    mValidFormat1 = True
                    mRunNumber = testnum
                    mRxxxxx = namearr(namearr.Length - 1)
                    mFcsUser = namearr(namearr.Length - 2)
                    mDivaYYYYMMDD = namearr(namearr.Length - 3)
                    mDivaYear = namearr(namearr.Length - 4)
                    mCytometer = namearr(namearr.Length - 5)
                    mRunDate = System.IO.Directory.GetCreationTime(DivaPath)
                End If
            End If
        Catch ex As Exception
            mValidFormat1 = False
        End Try

    End Sub

End Class
