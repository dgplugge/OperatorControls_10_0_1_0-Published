Imports System.IO
Imports System.Diagnostics
<Assembly: DebuggerDisplay("{ToString}", Target:=GetType(Date))>

Public Class SourceCodeInfo

    Private mCurrentSpec As String
    Public ReadOnly Property CurrentSpec() As String
        Get
            Return mCurrentSpec
        End Get
    End Property

    Private mCurrentFilename As String
    Public ReadOnly Property CurrentFilename() As String
        Get
            Return mCurrentFilename
        End Get
    End Property

    Private mCurrentFolder As String
    Public ReadOnly Property CurrentFolder() As String
        Get
            Return mCurrentFolder
        End Get
    End Property

    Private mCurrentDate As Date
    Public ReadOnly Property CurrentDate() As Date
        Get
            Return mCurrentDate
        End Get
    End Property

    Public Sub New(path As String)

        mCurrentSpec = path
        mCurrentFilename = System.IO.Path.GetFileNameWithoutExtension(path)
        'Dim yyyy = Format(System.IO.File.GetCreationTime(path), "yyyyMMddhhmmss")
        'Dim fileCreatedDate As DateTime = File.GetCreationTime(path)
        Dim fil As New IO.FileInfo(path)
        mCurrentDate = fil.LastWriteTime
        mCurrentFolder = System.IO.Path.GetFileNameWithoutExtension(System.IO.Path.GetDirectoryName(path))

    End Sub

End Class


Public Class SourceCodeComparer
    Implements IEqualityComparer(Of SourceCodeInfo)

    ' Products are equal if their names And product numbers are equal.
    ' If Equals() returns true for a pair of objects
    ' then GetHashCode() must return the same value for these objects.
    Private Function IEqualityComparer_Equals(x As SourceCodeInfo, y As SourceCodeInfo) As Boolean Implements IEqualityComparer(Of SourceCodeInfo).Equals
        ' Check whether the compared objects reference the same data.
        If (Object.ReferenceEquals(x, y)) Then Return True

        ' Check whether any of the compared objects Is null.
        If (x Is Nothing Or y Is Nothing) Then Return False

        ' Check whether the products' properties are equal.
        Return x.CurrentFilename = y.CurrentFilename And x.CurrentFolder = y.CurrentFolder

    End Function

    Private Function IEqualityComparer_GetHashCode(obj As SourceCodeInfo) As Integer Implements IEqualityComparer(Of SourceCodeInfo).GetHashCode

        ' Get hash code for the Name field if it Is Not null.
        If obj Is Nothing Then
            Return 0
        End If

        ' Get hash code for the Code field.
        Return New With {
                Key obj.CurrentFilename,
                Key obj.CurrentFolder
            }.GetHashCode()

    End Function

End Class

Public Class ModDateCompare

    Implements IComparer

    ' Calls CaseInsensitiveComparer.Compare with the parameters reversed.
    Public Function Compare(ByVal x As Object, ByVal y As Object) As Integer _
           Implements IComparer.Compare

        Return ModDateCompare(x, y)

    End Function

    Private Shared Function ModDateCompare(ByVal x As Object, ByVal y As Object) As Integer

        Dim File1 As SourceCodeInfo
        Dim File2 As SourceCodeInfo
        File1 = DirectCast(x, SourceCodeInfo)
        File2 = DirectCast(y, SourceCodeInfo)
        ModDateCompare = DateTime.Compare(File1.CurrentDate, File2.CurrentDate)
    End Function

End Class

