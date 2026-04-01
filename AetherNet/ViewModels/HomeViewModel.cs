using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using AetherNet.Models;
using AetherNet.Services;


namespace AetherNet.ViewModels
{
    public class HomeViewModel : INotifyPropertyChanged
    {
        // --------------------------------------------------------
        // INotifyPropertyChanged Implementation
        // --------------------------------------------------------
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // --------------------------------------------------------
        // Private Fields
        // --------------------------------------------------------
        private readonly GossipService _gossipService;
        private Node _localNode;

        // --------------------------------------------------------
        // Public Properties
        // --------------------------------------------------------
        public Node LocalNode
        {
            get => _localNode;
            set
            {
                _localNode = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Node> Peers { get; set; }
        public ObservableCollection<Node> Groups { get; set; }

        // --------------------------------------------------------
        // Constructor
        // --------------------------------------------------------
        public HomeViewModel()
        {
            _localNode = new Node("You");
            _localNode.IsOnline = true;
            Peers = new ObservableCollection<Node>();
            Groups = new ObservableCollection<Node>();
            _gossipService = new GossipService(_localNode);

            _gossipService.OnMessageReceived += HandleMessageReceived;

            LoadTestPeers();
        }

        // --------------------------------------------------------
        // Methods
        // --------------------------------------------------------
        private void HandleMessageReceived(Message message)
        {
            // UI notification logic will go here
        }

        private void LoadTestPeers()
        {
            Peers.Add(new Node("Noor") { IsOnline = true });
            Peers.Add(new Node("Hamdaan") { IsOnline = true });

            Groups.Add(new Node("Year 7") { IsOnline = true });
            Groups.Add(new Node("The Boys !!") { IsOnline = true });
            Groups.Add(new Node("The Coders") { IsOnline = true });
        }
    }
}