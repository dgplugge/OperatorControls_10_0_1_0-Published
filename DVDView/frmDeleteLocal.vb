Imports System.IO

Public Class frmDeleteLocal

    Private mDeleteLocalView As DeleteLocalView
    Public Property DeleteLocalView() As DeleteLocalView
        Get
            Return mDeleteLocalView
        End Get
        Set(ByVal value As DeleteLocalView)
            mDeleteLocalView = value
        End Set
    End Property

    Public Sub New(view As DeleteLocalView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        DeleteLocalView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmDeleteLocal_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lstLocalPaths.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        lstRemovablePaths.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        togDeleteOnlyFlag.Checked = DeleteLocalView.DeleteOnlyFlag

        cmdValidateMedia.Enabled = False
        cmdDeleteDVD.Enabled = False
        DeleteLocalView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = DeleteLocalView.Status
        End If

    End Sub

    Public Sub ReflectDVDControls()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDVDControls))
        Else
            cmdValidateMedia.Enabled = DeleteLocalView.ValidateDVDButtonOn
            cmdDeleteDVD.Enabled = DeleteLocalView.DeleteDVDButtonOn
        End If

    End Sub

    Private Sub lstLocals_DrawItem(sender As Object, e As System.Windows.Forms.DrawItemEventArgs) Handles lstLocalPaths.DrawItem

        ' Draw the background of the ListBox control for each item.
        e.DrawBackground()

        If ((e.State And DrawItemState.Selected) = DrawItemState.Selected) Then
            ' Define the default color of the brush as black.
            Dim myBrush As Brush = Brushes.Red
            ' Draw the current item text based on the current 
            ' Font and the custom brush settings.path
            e.Graphics.DrawString(lstLocalPaths.Items(e.Index).ToString(),
                e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)
        Else
            ' Define the default color of the brush as black.
            Dim myBrush As Brush = Brushes.Black

            ' Determine the color of the brush to draw each item based on   
            ' the index of the item to draw.
            If DeleteLocalView.LocalDisplayMatchIndexList.Contains(e.Index) Then myBrush = Brushes.IndianRed

            Dim currentsize = e.Font.Size
            'currentsize = 9

            '            Dim MyFont = New Font(e.Font.Name, currentsize, e.Font.Style, e.Font.Unit)

            ' Draw the current item text based on the current 
            ' Font and the custom brush settings.
            e.Graphics.DrawString(lstLocalPaths.Items(e.Index).ToString(),
                e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)
        End If

        ' If the ListBox has focus, draw a focus rectangle around  _ 
        ' the selected item.
        e.DrawFocusRectangle()


    End Sub

    Private Sub lstremovable_DrawItem(sender As Object, e As System.Windows.Forms.DrawItemEventArgs) Handles lstRemovablePaths.DrawItem

        ' Draw the background of the ListBox control for each item.
        e.DrawBackground()

        If ((e.State And DrawItemState.Selected) = DrawItemState.Selected) Then
            ' Define the default color of the brush as black.
            Dim myBrush As Brush = Brushes.Red
            ' Draw the current item text based on the current 
            ' Font and the custom brush settings.path
            e.Graphics.DrawString(lstRemovablePaths.Items(e.Index).ToString(),
                e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)
        Else
            ' Define the default color of the brush as black.
            Dim myBrush As Brush = Brushes.Black

            ' Determine the color of the brush to draw each item based on   
            ' the index of the item to draw.
            If DeleteLocalView.RemovableMatchDisplayIndexList.Contains(e.Index) Then myBrush = Brushes.LimeGreen

            Dim currentsize = e.Font.Size
            'currentsize = 9

            '            Dim MyFont = New Font(e.Font.Name, currentsize, e.Font.Style, e.Font.Unit)

            ' Draw the current item text based on the current 
            ' Font and the custom brush settings.
            e.Graphics.DrawString(lstRemovablePaths.Items(e.Index).ToString(),
                e.Font, myBrush, e.Bounds, StringFormat.GenericDefault)
        End If

        ' If the ListBox has focus, draw a focus rectangle around  _ 
        ' the selected item.
        e.DrawFocusRectangle()

    End Sub

    Public Sub ReflectLocalList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectLocalList))
        Else
            lstLocalPaths.Items.Clear()
            For Each item In DeleteLocalView.LocalDisplayList
                lstLocalPaths.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectRemovableList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRemovableList))
        Else
            lstRemovablePaths.Items.Clear()
            For Each item In DeleteLocalView.RemovableDisplayList
                lstRemovablePaths.Items.Add(item)
            Next
        End If

    End Sub

    Private Sub cmdValidateDVD_Click_1(sender As Object, e As EventArgs) Handles cmdValidateMedia.Click

        DeleteLocalView.TriggerValidateDVDEvent()

    End Sub

    Private Sub cmdDeleteDVD_Click(sender As Object, e As EventArgs) Handles cmdDeleteDVD.Click

        DeleteLocalView.TriggerDeleteLocalEvent()

    End Sub

    Private Sub cmdSetting_Click(sender As Object, e As EventArgs) Handles cmdSetting.Click

        DeleteLocalView.TriggerDVDSettingEvent()

    End Sub

    Private Sub cmdReadDVD_Click_1(sender As Object, e As EventArgs) Handles cmdReadRemovableMedia.Click

        cmdValidateMedia.Enabled = False
        cmdDeleteDVD.Enabled = False

        DeleteLocalView.TriggerReadMediaEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub lstDeleteOnlyFlag_CheckedChanged(sender As Object, e As EventArgs) Handles togDeleteOnlyFlag.CheckedChanged

        DeleteLocalView.DeleteOnlyFlag = togDeleteOnlyFlag.Checked
        DeleteLocalView.TriggerDeleteOnlyFlagEvent

    End Sub

    Public Sub ReflectValidation()

        togDeleteOnlyFlag.Enabled = DeleteLocalView.ValidationFlag

    End Sub
End Class