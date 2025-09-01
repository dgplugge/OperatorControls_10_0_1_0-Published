' Name:     FCS File Class
' Author:   Donald G Plugge
' Date:     07/17/07
' Purpose:  
Imports System.IO

Public Class FCS_List

    ' dgp rev 6/1/07 file list
    Private m_List_Spec As String
    Public ReadOnly Property List_Spec() As String
        Get
            Return System.IO.Path.Combine(Work_Path, "fcs_files.lis")
        End Get
    End Property

    ' dgp rev 6/1/07 lines of list file
    Private m_List_Lines As Collection
    Public Property List_Lines() As Collection
        Get
            Return m_List_Lines
        End Get
        Set(ByVal value As Collection)
            m_List_Lines = value
        End Set
    End Property

    ' dgp rev 6/1/07 runs in file list
    Private m_Runs As Dictionary(Of String, Run_Info)
    Public Property Runs() As Dictionary(Of String, Run_Info)
        Get
            Return m_Runs
        End Get
        Set(ByVal value As Dictionary(Of String, Run_Info))
            m_Runs = value
        End Set
    End Property

    ' dgp rev 6/1/07 are any of the files invalid
    Private m_Valid As Boolean
    Public Property Valid() As Boolean
        Get
            Return m_Valid
        End Get
        Set(ByVal value As Boolean)
            m_Valid = value
        End Set
    End Property

    ' dgp rev 6/1/07 does the file list need to be rewritten
    Private m_Rewrite_Flag As Boolean = False
    Public Property Rewrite_Flag() As Boolean
        Get
            Return m_Rewrite_Flag
        End Get
        Set(ByVal value As Boolean)
            m_Rewrite_Flag = value
        End Set
    End Property

    ' dgp rev 6/1/07 missing files
    Private m_Missing As Collection
    Public Property Missing() As Collection
        Get
            Return m_Missing
        End Get
        Set(ByVal value As Collection)
            m_Missing = value
        End Set
    End Property

    ' dgp rev 6/1/07 work path 
    Private m_Work_Path As String
    Public ReadOnly Property Work_Path() As String
        Get
            Return m_Work_Path
        End Get
    End Property

    ' dgp rev 6/1/07 
    Private m_Invalid_Run As ArrayList
    Public ReadOnly Property Invalid_Run() As ArrayList
        Get
            Return m_Invalid_Run
        End Get
    End Property

    ' dgp rev 6/1/07 
    Private m_Unique_Runs As ArrayList
    Public ReadOnly Property Unique_Runs() As ArrayList
        Get
            Return m_Unique_Runs
        End Get
    End Property

    Private m_Sync_Runs As ArrayList
    Public ReadOnly Property Sync_Runs() As ArrayList
        Get
            Return m_Sync_Runs
        End Get
    End Property

    Private m_File_Names As ArrayList
    Public ReadOnly Property File_Names() As ArrayList
        Get
            Return m_File_Names
        End Get
    End Property

    ' dgp rev 6/1/07 
    Private m_Data_Root As String
    Public ReadOnly Property Data_Root() As String
        Get
            Return m_Data_Root
        End Get
    End Property

    Public Sub Rename_Run(ByVal fromRun As String, ByVal toRun As String)

        Dim idx
        For idx = 0 To Sync_Runs.Count - 1
            If (Sync_Runs.Item(idx) = fromRun) Then Sync_Runs.Item(idx) = toRun
        Next

        If (Unique_Runs.Contains(fromRun)) Then
            Unique_Runs.Remove(fromRun)
            Unique_Runs.Add(toRun)
        End If

    End Sub

    ' dgp rev 6/1/07 recreate the file list with the new data root
    Public Function Recreate_List() As Boolean

        Dim sw As New StreamWriter(List_Spec)
        Dim idx As Integer
        Dim file_test As String
        For idx = 0 To File_Names.Count - 1
            file_test = System.IO.Path.Combine(System.IO.Path.Combine(Data_Root, Sync_Runs(idx)), File_Names(idx))
            If (System.IO.File.Exists(file_test)) Then sw.WriteLine(file_test)
        Next
        sw.Close()

    End Function
    ' dgp rev 6/1/07 can we correct the error by simply changing the data root?
    ' dgp rev 11/28/07 get the DataRoot from one place
    Public Function Change_Data_Root(ByVal new_root As String) As Boolean

        Change_Data_Root = True ' assume success

        Dim idx As Integer
        Dim file_test As String
        For idx = 0 To File_Names.Count - 1
            file_test = System.IO.Path.Combine(System.IO.Path.Combine(new_root, Sync_Runs(idx)), File_Names(idx))
            If (Not System.IO.File.Exists(file_test)) Then Change_Data_Root = False
        Next
        If (Change_Data_Root) Then m_Data_Root = new_root

    End Function

    ' dgp rev 6/1/07 Extract the data root from the first entry
    Public Sub Extract_Files()

        ' cycle thru the lines of the fcs list and check each file
        If (List_Lines.Count > 0) Then
            Dim item
            Dim path_arr() As String
            Dim file_name As String
            Dim run_name As String
            Dim full_name As String
            For Each item In List_Lines
                path_arr = item.ToLower.Split("\")
                file_name = path_arr(path_arr.Length - 1)
                run_name = path_arr(path_arr.Length - 2)
                full_name = System.IO.Path.Combine(System.IO.Path.Combine(Data_Root, run_name), file_name)
                If (Not System.IO.File.Exists(full_name)) Then
                    Valid = False
                    If (Not Invalid_Run.Contains(run_name)) Then Invalid_Run.Add(run_name)
                End If
                m_File_Names.Add(file_name)
                m_Sync_Runs.Add(run_name)
            Next
        End If

    End Sub

    ' dgp rev 6/1/07 Extract the data root from the first entry
    Public Sub Extract_Runs()

        If (List_Lines.Count > 0) Then
            Dim item
            For Each item In List_Lines
                Dim path_arr() As String = item.ToLower.Split("\")
                Dim run_name As String = path_arr(path_arr.Length - 2)
                If (Not m_Unique_Runs.Contains(run_name)) Then m_Unique_Runs.Add(run_name)
            Next
        End If

    End Sub
    ' dgp rev 6/1/07 Extract the data root from the first entry
    ' dgp rev 11/28/07 get the DataRoot from one place
    Public Sub Extract_Root()

        If (List_Lines.Count > 0) Then
            Dim path_arr() As String = List_Lines.Item(1).ToLower.Split("\")
            Dim idx
            m_Data_Root = path_arr(0)
            Dim cnt As Integer = path_arr.Length - 3
            If (cnt < 2) Then cnt = 0
            For idx = 1 To cnt
                m_Data_Root = System.IO.Path.Combine(m_Data_Root, path_arr(idx))
            Next
        End If

    End Sub

    Private Sub Init(ByVal work_path As String)

        ' init all the variables
        Dim sr As StreamReader

        List_Lines = New Collection
        m_Missing = New Collection
        m_Invalid_Run = New ArrayList
        m_Unique_Runs = New ArrayList
        m_File_Names = New ArrayList
        m_Sync_Runs = New ArrayList

        m_Work_Path = work_path

        If (System.IO.File.Exists(List_Spec)) Then
            sr = New StreamReader(List_Spec)
            While (Not sr.EndOfStream)
                List_Lines.Add(sr.ReadLine)
            End While
            sr.Close()
            Valid = (List_Lines.Count > 0)

            Extract_Runs()

            Extract_Files()

            Extract_Root()
        Else
            Valid = False
        End If

    End Sub

    ' dgp rev 6/1/07 initialize the object by reading the list
    Public Sub New(ByVal work_path As String, ByVal data_root As String)

        m_Data_Root = data_root
        Init(work_path)

    End Sub

    ' dgp rev 6/1/07 initialize the object by reading the list
    Public Sub New(ByVal work_path As String)

        Init(work_path)

    End Sub

End Class
