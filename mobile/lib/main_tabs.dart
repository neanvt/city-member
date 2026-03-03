import 'package:flutter/material.dart';
import 'organizations_page.dart';

class MainTabs extends StatefulWidget {
  final String? selectedCity;

  const MainTabs({super.key, this.selectedCity});

  @override
  State<MainTabs> createState() => _MainTabsState();
}

class _MainTabsState extends State<MainTabs> with TickerProviderStateMixin {
  late TabController _tabController;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 5, vsync: this);

    // Pre-warm the tab controller to avoid initial frame drops
    WidgetsBinding.instance.addPostFrameCallback((_) {
      // Allow initial render to complete before any heavy operations
    });
  }

  @override
  void dispose() {
    _tabController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    // Cache theme values for better performance
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final scaffoldBg = isDark
        ? const Color(0xFF101922)
        : const Color(0xFFF6F7F8);
    final borderColor = isDark
        ? const Color(0xFF374151)
        : const Color(0xFFD1D5DB);
    final unselectedColor = isDark
        ? const Color(0xFF6B7280)
        : const Color(0xFF9CA3AF);

    return Scaffold(
      body: TabBarView(
        controller: _tabController,
        children: [
          OrganizationsPage(selectedCity: widget.selectedCity),
          // MemberListPage(tabController: _tabController),
          const EventsPage(),
          const OffersPage(),
          const ProfilePage(),
        ],
      ),
      bottomNavigationBar: Container(
        decoration: BoxDecoration(
          color: scaffoldBg,
          border: Border(top: BorderSide(color: borderColor)),
        ),
        child: TabBar(
          controller: _tabController,
          indicatorColor: const Color(0xFF137FEC),
          indicatorWeight: 3,
          tabs: const [
            Tab(icon: Icon(Icons.business), text: 'Organizations'),
            // Tab(icon: Icon(Icons.people), text: 'Members'),
            Tab(icon: Icon(Icons.event), text: 'Events'),
            Tab(icon: Icon(Icons.local_offer), text: 'Offers'),
            Tab(icon: Icon(Icons.person), text: 'Profile'),
          ],
          labelColor: const Color(0xFF137FEC),
          unselectedLabelColor: unselectedColor,
        ),
      ),
    );
  }
}

// Placeholder pages for other tabs

class EventsPage extends StatelessWidget {
  const EventsPage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Events'),
        backgroundColor: Theme.of(context).scaffoldBackgroundColor,
        elevation: 0,
      ),
      body: const Center(child: Text('Events page coming soon!')),
    );
  }
}

class OffersPage extends StatelessWidget {
  const OffersPage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Offers'),
        backgroundColor: Theme.of(context).scaffoldBackgroundColor,
        elevation: 0,
      ),
      body: const Center(child: Text('Offers page coming soon!')),
    );
  }
}

class ProfilePage extends StatelessWidget {
  const ProfilePage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Profile'),
        backgroundColor: Theme.of(context).scaffoldBackgroundColor,
        elevation: 0,
      ),
      body: const Center(child: Text('Profile page coming soon!')),
    );
  }
}
