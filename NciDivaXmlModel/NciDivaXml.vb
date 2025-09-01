Imports ExperInfoModel

Public Class NciDivaXml

    Public Sub New(path As String)

        mLocalPath = path
        If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
            mLocalSpec = System.IO.Directory.GetFiles(path, "*.xml")(0)
            mMyOriginalDoc = XDocument.Load(mLocalSpec)
            mOriginalExperimentElement = (From item In mMyOriginalDoc.Elements("bdfacs").Elements("experiment") Select item).ToList
            mOriginalNciXElement = (From item In mMyOriginalDoc.Elements("bdfacs").Elements("experiment").Elements("NCI") Select item).ToList
        End If

    End Sub

    Public Sub LockInModifications()

        mOriginalNciXElement = ModifiedNciXElement

    End Sub

    Private mOriginalExperimentElement As List(Of XElement)
    Public ReadOnly Property OriginalExperimentElement() As List(Of XElement)
        Get
            Return mOriginalExperimentElement
        End Get
    End Property

    Private mModifyExperimentElement = Nothing
    Public ReadOnly Property ModifyExperimentElement() As List(Of XElement)
        Get
            If mModifyExperimentElement Is Nothing Then mModifyExperimentElement = (From item In MyModDoc.Elements("bdfacs").Elements("experiment") Select item).ToList
            Return mModifyExperimentElement
        End Get
    End Property

    Private mValidNciXml = Nothing
    Public ReadOnly Property ValidNciXml() As Boolean
        Get
            If mValidNciXml Is Nothing Then Validate()
            Return mValidNciXml
        End Get
    End Property

    Private Function DetermineUser() As Boolean

        DetermineUser = False
        mUserAssignedFlag = False
        mAssignedNCIUser = ""
        If Not OriginalNciXElement.Count = 0 Then
            Dim user = ModifiedNciXElement.Attributes.Where(Function(x) x.Name.LocalName.Equals("user", StringComparison.OrdinalIgnoreCase)).ToList
            If Not user.Count = 0 Then
                mAssignedNCIUser = user(0).Value
                mUserAssignedFlag = True
                DetermineUser = True
            End If
        End If

    End Function

    Private mAssignedNCIUser = Nothing
    Public ReadOnly Property AssignedNCIUser As String
        Get
            If mAssignedNCIUser Is Nothing Then DetermineUser()
            Return mAssignedNCIUser
        End Get
    End Property

    Private mChangedFlag = Nothing
    Public ReadOnly Property ChangedFlag() As Boolean
        Get
            Dim tmp = (From item In mMyOriginalDoc.Elements("bdfacs").Elements("experiment").Elements("NCI") Select item).ToList
            mChangedFlag = True
            If tmp.Count = 1 And OriginalNciXElement.Count = 1 Then
                mChangedFlag = Not tmp(0).ToString = OriginalNciXElement(0).ToString
            End If
            Return mChangedFlag
        End Get
    End Property

    Private mUserAssignedFlag = Nothing
    Public ReadOnly Property UserAssignedFlag() As Boolean
        Get
            If mUserAssignedFlag Is Nothing Then DetermineUser()
            Return mUserAssignedFlag
        End Get
    End Property

    Private Sub CheckOriginalUser()

        mOriginalUserFlag = False
        mOriginalUser = ""
        If Not OriginalNciXElement.Count = 0 Then
            Dim user = OriginalNciXElement.Attributes.Where(Function(x) x.Name.LocalName.Equals("user", StringComparison.OrdinalIgnoreCase)).ToList
            mOriginalUser = user(0).Value
            mOriginalUserFlag = True
        End If

    End Sub

    Private mOriginalUserFlag = Nothing
    Public ReadOnly Property OriginalUserFlag() As Boolean
        Get
            If mOriginalUserFlag Is Nothing Then CheckOriginalUser()
            Return mOriginalUserFlag
        End Get
    End Property

    Private mOriginalUser = Nothing
    Public ReadOnly Property OriginalUser() As String
        Get
            If mOriginalUser Is Nothing Then CheckOriginalUser()
            Return mOriginalUser
        End Get
    End Property

    Public Sub ModifyUser(usr As String)

        NihUser = usr
        If Not ModifiedNciXElement.Count = 0 Then

            Dim user = ModifiedNciXElement.Attributes.Where(Function(x) x.Name.LocalName.Equals("user", StringComparison.OrdinalIgnoreCase)).ToList
            Dim KeyName = "user"
            If Not user.Count = 0 Then KeyName = user(0).Name.LocalName
            ModifiedNciXElement(0).SetAttributeValue(KeyName, usr)

            Dim element = ModifiedNciXElement.Elements.Where(Function(x) x.Name.LocalName.Equals("NihUser", StringComparison.OrdinalIgnoreCase)).ToList
            KeyName = "NihUser"
            If Not element.Count = 0 Then KeyName = element(0).Name.LocalName
            ModifiedNciXElement(0).SetElementValue(KeyName, usr)

        End If

    End Sub

    Public Sub Validate()

        mValidNciXml = Not OriginalNciXElement.Count = 0

    End Sub

    Private mMyModDoc = Nothing
    Public ReadOnly Property MyModDoc() As XDocument
        Get
            If mMyModDoc Is Nothing Then mMyModDoc = XDocument.Load(LocalSpec)
            Return mMyModDoc
        End Get
    End Property


    Private mMyOriginalDoc As XDocument
    Public ReadOnly Property MyOriginalDoc() As XDocument
        Get
            Return mMyOriginalDoc
        End Get
    End Property

    Private mOriginalNciXElement As List(Of XElement)
    Public ReadOnly Property OriginalNciXElement() As List(Of XElement)
        Get
            Return mOriginalNciXElement
        End Get
    End Property

    Private mModifiedNciXElement = Nothing
    Public ReadOnly Property ModifiedNciXElement() As List(Of XElement)
        Get
            If mModifiedNciXElement Is Nothing Then
                mModifiedNciXElement = (From item In MyModDoc.Elements("bdfacs").Elements("experiment").Elements("NCI") Select item).ToList
                If mModifiedNciXElement.Count = 0 Then
                    Dim newele As XElement = New XElement("NCI")
                    Dim exper = (From item In MyModDoc.Elements("bdfacs").Elements("experiment") Select item).ToList
                    exper(0).Add(newele)
                    mModifiedNciXElement = (From item In MyModDoc.Elements("bdfacs").Elements("experiment").Elements("NCI") Select item).ToList
                End If
            End If
            Return mModifiedNciXElement
        End Get
    End Property

    Private mLocalPath As String
    Public ReadOnly Property LocalPath As String
        Get
            Return mLocalPath
        End Get
    End Property

    Private mLocalSpec As String
    Public ReadOnly Property LocalSpec As String
        Get
            Return mLocalSpec
        End Get
    End Property

    Private Function AddNCIAttr(key As String, newval As String) As Boolean

        '        Dim exper = (From item In MyModDoc.Elements("bdfacs").Elements("experiment") Select item).ToList
        If ModifyExperimentElement.Count = 0 Then Return False
        If ModifiedNciXElement.Count = 0 Then
            Dim newele As XElement = New XElement("NCI", New XAttribute(key, newval))
            ModifyExperimentElement(0).Add(newele)
        Else
            ModifiedNciXElement(0).SetAttributeValue(key, newval)
        End If
        mAssignedNCIUser = Nothing
        Return True

    End Function

    Public Sub SaveNoNci()

        If Not MyOriginalDoc.Elements("bdfacs").Elements("experiment").Elements("NCI").ToList.Count = 0 Then
            MyOriginalDoc.Elements("bdfacs").Elements("experiment").Elements("NCI").Remove
        End If

        MyOriginalDoc.Save(LocalSpec)
        mAssignedNCIUser = Nothing

    End Sub

    Public Sub SaveModifications()

        If UserAssignedFlag Then
            MyModDoc.Save(LocalSpec)
            mAssignedNCIUser = Nothing
        End If

    End Sub

    Private mExperimentName As String
    Public ReadOnly Property ExperimentName() As String
        Get
            Return ExperInfo.DivaExper.ExperName
        End Get
    End Property

    Private mExperInfo = Nothing
    Public ReadOnly Property ExperInfo() As ExperInfoModel.ExperInfo
        Get
            If mExperInfo Is Nothing Then mExperInfo = New ExperInfoModel.ExperInfo(LocalPath)
            Return mExperInfo
        End Get
    End Property

    Public Event AnalyzeEvent()

    Private mExperInfoDataTable As DataTable
    Public Property ExperInfoDataTable() As DataTable
        Get
            Return mExperInfoDataTable
        End Get
        Set(ByVal value As DataTable)
            mExperInfoDataTable = value
        End Set
    End Property

    Private mExperInfoHash As Hashtable
    Public Property ExperInfoHash() As Hashtable
        Get
            Return mExperInfoHash
        End Get
        Set(ByVal value As Hashtable)
            mExperInfoHash = value
        End Set
    End Property

    Private mYYYYMMDD = Nothing
    Public ReadOnly Property YYYYMMDD() As String
        Get
            If mYYYYMMDD Is Nothing Then mYYYYMMDD = ExperInfo.DivaTime.YYYYMMDD
            Return mYYYYMMDD
        End Get
    End Property

    Private mSpecimenName = Nothing
    Public ReadOnly Property SpecimenName() As String
        Get
            If mSpecimenName Is Nothing Then mSpecimenName = ExperInfo.DivaExper.SpecimenName
            Return mSpecimenName
        End Get
    End Property

    Private mNihUser As String = ""
    Public Property NihUser() As String
        Get
            Return mNihUser
        End Get
        Set(ByVal value As String)
            mNihUser = value
        End Set
    End Property

    Private mRunNumber = Nothing
    Public Property RunNumber() As Integer
        Get
            If mRunNumber Is Nothing Then mRunNumber = ExperInfo.DivaExper.RunNum
            Return mRunNumber
        End Get
        Set(ByVal value As Integer)
            mRunNumber = value
        End Set
    End Property

    Private mRxxxxx As String
    Public ReadOnly Property Rxxxxx() As String
        Get
            If mRxxxxx Is Nothing Then mRxxxxx = String.Format("R{0:D5}", RunNumber)
            Return mRxxxxx
        End Get
    End Property

    Private mSerialNumber = Nothing
    Public ReadOnly Property SerialNumber() As String
        Get
            If mSerialNumber Is Nothing Then mSerialNumber = ExperInfo.DivaTime.SerialNumber
            Return mSerialNumber
        End Get
    End Property

    Private mChecksum = Nothing
    Public ReadOnly Property Checksum() As String
        Get
            If mChecksum Is Nothing Then mChecksum = ExperInfo.DivaExper.Checksum
            Return mChecksum
        End Get
    End Property

    Private mStartTime = Nothing
    Public ReadOnly Property StartTime() As DateTime
        Get
            If mStartTime Is Nothing Then mStartTime = ExperInfo.DivaTime.StartTime
            Return mStartTime
        End Get
    End Property

    Private mEndTime = Nothing
    Public ReadOnly Property EndTime() As DateTime
        Get
            If mEndTime Is Nothing Then mEndTime = ExperInfo.DivaTime.EndTime
            Return mEndTime
        End Get
    End Property

    Private Sub AnalyzeExperInfoThread()

        ExperInfoDataTable = New DataTable("Exper Info")

        Dim mycol As DataColumn
        mycol = New DataColumn("Name")
        ExperInfoDataTable.Columns.Add(mycol)
        mycol = New DataColumn("Value")
        ExperInfoDataTable.Columns.Add(mycol)

        Dim myRow As DataRow

        ExperInfoHash = New Hashtable

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "YYYYMMDD"
        myRow.Item(1) = ExperInfo.DivaTime.YYYYMMDD
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("YYYYMMDD", ExperInfo.DivaTime.YYYYMMDD)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "SerialNumber"
        myRow.Item(1) = ExperInfo.DivaTime.SerialNumber
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("SerialNumber", ExperInfo.DivaTime.SerialNumber)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "Checksum"
        myRow.Item(1) = ExperInfo.DivaExper.Checksum
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("Checksum", ExperInfo.DivaExper.Checksum)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "StartTime"
        myRow.Item(1) = ExperInfo.DivaTime.StartTime
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("StartTime", ExperInfo.DivaTime.StartTime)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "EndTime"
        myRow.Item(1) = ExperInfo.DivaTime.EndTime
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("EndTime", ExperInfo.DivaTime.EndTime)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "DivaDate"
        myRow.Item(1) = ExperInfo.DivaTime.DivaDate
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("DivaDate", ExperInfo.DivaTime.DivaDate)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "Specimen"
        myRow.Item(1) = ExperInfo.DivaExper.SpecimenName
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("Specimen", ExperInfo.DivaExper.SpecimenName)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "RunNum"
        myRow.Item(1) = ExperInfo.DivaExper.RunNum
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("RunNum", ExperInfo.DivaExper.RunNum)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "Rxxxxx"
        myRow.Item(1) = ExperInfo.DivaExper.Rxxxxx
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("Rxxxxx", ExperInfo.DivaExper.Rxxxxx)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "NihUser"
        myRow.Item(1) = NihUser
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("NihUser", NihUser)

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "ExperName"
        myRow.Item(1) = ExperInfo.DivaExper.ExperName
        ExperInfoDataTable.Rows.Add(myRow)
        ExperInfoHash.Add("ExperName", ExperInfo.DivaExper.ExperName)

        RaiseEvent AnalyzeEvent()

    End Sub

    Public Sub AnalyzeNCI()

        AnalyzeExperInfoThread()

    End Sub

    Public Function IncorporateNCI(usr As String) As Boolean

        IncorporateNCI = True
        NihUser = usr
        ExperInfoHash("NihUser") = NihUser
        For Each row As DictionaryEntry In ExperInfoHash

            Try
                If AddElement(row.Key, row.Value) Then
                    Dim info5 = ModifiedNciXElement
                End If
            Catch ex As Exception
                IncorporateNCI = False
            End Try

        Next

        Try
            ModifiedNciXElement(0).SetAttributeValue("User", NihUser)
        Catch ex As Exception
            IncorporateNCI = False
        End Try

    End Function


    Public Function IncorporateNCI() As Boolean

        IncorporateNCI = True

        For Each row As DictionaryEntry In ExperInfoHash

            Try
                If AddElement(row.Key, row.Value) Then
                    Dim info5 = ModifiedNciXElement
                End If
            Catch ex As Exception
                IncorporateNCI = False
            End Try

        Next

    End Function

    Public Sub ClearNCI()

        If MyModDoc.Elements("bdfacs").Elements("experiment").Elements("NCI") IsNot Nothing Then
            MyModDoc.Elements("bdfacs").Elements("experiment").Elements("NCI").Remove
        End If

    End Sub

    Private Function AddElement(key As String, newval As String) As Boolean

        If ModifiedNciXElement.Count = 0 Then Return False
        ModifiedNciXElement(0).SetElementValue(key, newval)
        mAssignedNCIUser = Nothing
        Return True

    End Function

End Class
