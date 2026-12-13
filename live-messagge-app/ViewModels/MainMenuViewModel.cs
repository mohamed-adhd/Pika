using System.Collections.Generic;
using System.Net.Sockets;
using Tmds.DBus.Protocol;
using live_message_app.Services;
using static System.Console;
namespace live_message_app.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using live_message_app.Views;
using Avalonia.Threading;
using MailKit.Net.Smtp;
using MimeKit;
public partial class MainMenuViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _main;
    public Views.MainMenu _men;
    [ObservableProperty]
    private bool is_invite_open = false,is_setting_open = false;

    [ObservableProperty] private List<invites> pendingInvites;
    [ObservableProperty]private List<Messagestruct> messageslist = new();
    [ObservableProperty]private List<user> flist = new();
    [ObservableProperty] private user? selectedUser;
    [ObservableProperty] private user cu;
    [ObservableProperty] private List<Messagestruct> selectedMessages=new();
    [ObservableProperty] private string messageToSend="";
    [ObservableProperty] private string inviteUsername;
    [ObservableProperty] private string setusername = "";
    [ObservableProperty] private string setname = "";
    [ObservableProperty] private string setgmail = "";
    [ObservableProperty] private string setinfo = "";
    
    partial void OnSelectedUserChanged(user? value)
    {
        WriteLine($"Selected user: {value?.username}");
        if (value == null)
            return;
        
        SelectedMessages = _main.Db.selecmsg(_main.Id,SelectedUser.id);
        WriteLine($"Messages loaded: {SelectedMessages.Count}");        
        MessageToSend = "";

        
    }

    public MainMenuViewModel(MainWindowViewModel main)
    {
        _main = main;
        Cu=_main.Db.search_by_id(_main.Id,_main.Id);
        PendingInvites = _main.Db.fetch_invites(_main.Id);
        Messageslist = _main.Db.Fetchmessages(_main.Id);
        Flist = _main.Db.Fetchfriends(Messageslist, _main.Id);
        _main.PropertyChanged += Main_PropertyChanged;
        
    }

    
//yes , i added the whole block of smtp here just for a single email sending , because lemme tell u what i aint doing , i am NOT repassing the recovery viemodel instance as a parameter in this repo last moments....
    [RelayCommand]
    private void Delacc()
    {
        _main.Deleted = true;
        _main.Currentpage = new LoginViewModel(_main);
        user temp = _main.Db.search_by_id(_main.Id,_main.Id);
        string gmail = _main.Db.get_gmail(temp.username);
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress("pika", "midouamdouni4@gmail.com"));
        msg.To.Add(new MailboxAddress("", gmail));
        msg.Subject = "Account Deletion";
        msg.Body = new TextPart("html")
        {
            Text = $"""
                    <div style="font-family: Arial, sans-serif; max-width: 480px; margin: auto; padding: 32px; background: #f9f9f9; border-radius: 12px;">
                        
                        <h2 style="color: #6366F1;">🔑Account deleted</h2>
                        
                        <p style="color: #333;">wsupp <b>{temp.username}</b>,</p>
                        
                        <p style="color: #333;">your account has been nuked!</p>
                        
                        
                        <p style="color: #666; font-size: 13px; margin-top: 24px;">
                            didn't delete your account? we re sorry for that but at this point we cant do anything :( , 
                            but you could message us about this and we ll send u a free ice cream coupon :D
                        </p>
                        
                        <hr style="border: none; border-top: 1px solid #ddd; margin: 24px 0;"/>
                        
                        <p style="color: #999; font-size: 12px;">
                            Sincerely,<br/>
                            <b style="color: #6366F1;">Pika Team</b> — Mohamed
                        </p>

                    </div>
                    """
        };
        using var client = new SmtpClient();
        client.Connect("smtp.gmail.com", 587, false);
        client.Authenticate("midouamdouni4@gmail.com", "jxjhveqftdssqpgh");
        client.Send(msg);
        client.Disconnect(true);
        _main.Db.delete(_main.Id);
       
        packet p = new();
        p.From = _main.Id;
        p.Type = "delete";
        _main.network.sendpacket(p);
    }
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
    
    [RelayCommand]
    private void GoToLogin()
    {
        _main.Currentpage = new LoginViewModel(_main);
    }

    [RelayCommand]
    private void open_invite()
    {
        Is_invite_open = true;
        Is_setting_open = false;
    }
    [RelayCommand]
    private void close_invite()
    {
        Is_invite_open = false;
    }
    [RelayCommand]
    private void open_setting()
    {
        Is_setting_open = true;
        Is_invite_open = false;
    }
    [RelayCommand]
    private void close_setting()
    {
        Is_setting_open = false;
    }

    
    [RelayCommand]
    private void SendInvite()
    {
        packet temps=new();
        temps.Text = InviteUsername;
        temps.Type = "request";
        temps.From = _main.Id;
        int s = _main.Db.get_id(InviteUsername);
        temps.To = s;
        
        _main.network.sendpacket(temps);
        user temp = _main.Db.search_by_username(InviteUsername);
    }
    [RelayCommand]
    private void SendMessage()
    {
        int ord = _main.Db.neword(_main.Id, SelectedUser.id);
        _main.Db.addmsg(MessageToSend,_main.Id,SelectedUser.id,ord);
        packet temp=new();
        temp.Text = MessageToSend;
        temp.Type = "message";
        temp.From = _main.Id;
        temp.To = SelectedUser.id;
        
        _main.network.sendpacket(temp);
        
        SelectedMessages = _main.Db.selecmsg(_main.Id,SelectedUser.id);
        WriteLine($"Messages loaded: {SelectedMessages.Count}");        
        MessageToSend = "";
        
    }
    private void Main_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MainWindowViewModel.Updates) &&
            e.PropertyName != nameof(MainWindowViewModel.New_invites) &&
            e.PropertyName != nameof(MainWindowViewModel.Accepted))
            return;

        Dispatcher.UIThread.Post(() =>
        {
            if (e.PropertyName == nameof(MainWindowViewModel.Updates))
            {
                if (SelectedUser == null) return;

                var p = _main.Updates;

                bool belongsToOpenChat =
                    (p.From == _main.Id && p.To == SelectedUser.id) ||
                    (p.From == SelectedUser.id && p.To == _main.Id);

                if (belongsToOpenChat)
                {
                    SelectedMessages = _main.Db.selecmsg(_main.Id, SelectedUser.id);
                    Messageslist = _main.Db.Fetchmessages(_main.Id);
                    Flist = _main.Db.Fetchfriends(Messageslist, _main.Id);
                }
            }
            else if (e.PropertyName == nameof(MainWindowViewModel.New_invites))
            {
                if (_main.New_invites.To == _main.Id)
                    PendingInvites = _main.Db.fetch_invites(_main.Id);
            }
            else if (e.PropertyName == nameof(MainWindowViewModel.Accepted))
            {
                Messageslist = _main.Db.Fetchmessages(_main.Id);
                Flist = _main.Db.Fetchfriends(Messageslist, _main.Id);
            }
        });
    }
    

    [RelayCommand]
    public void acceptInvite(invites i)
    {
        _main.Db.add_friends(i.from_id,i.to_id);
        _main.Db.delete_invite(i);
        PendingInvites.Remove(i);
        _main.Db.delete_invite(i);
        Messageslist = _main.Db.Fetchmessages(_main.Id);
        Flist = _main.Db.Fetchfriends(Messageslist, _main.Id);
        PendingInvites = _main.Db.fetch_invites(_main.Id);
        packet p = new();
        p.Type = "accepted";
        p.From = i.from_id;
        p.To = i.to_id;
        _main.network.sendpacket(p);
        
    }
    [RelayCommand]
    public void refuseInvite(invites i)
    {
        _main.Db.delete_invite(i);
        PendingInvites.Remove(i);
        PendingInvites = _main.Db.fetch_invites(_main.Id);
    }

    
    
}


