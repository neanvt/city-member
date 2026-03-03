import 'dart:async';
import 'package:flutter/material.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'package:provider/provider.dart';
import 'package:mobile/member_list_page.dart';
import 'providers/member_provider.dart';
import 'models/member.dart';

class OrganizationDetailTabs extends StatefulWidget {
  final String organizationName;
  final int organizationId;

  const OrganizationDetailTabs({
    super.key,
    required this.organizationName,
    required this.organizationId,
  });

  @override
  State<OrganizationDetailTabs> createState() => _OrganizationDetailTabsState();
}

class _OrganizationDetailTabsState extends State<OrganizationDetailTabs>
    with TickerProviderStateMixin {
  late TabController _tabController;
  late PageController _officerPageController;
  late PageController _birthdayPageController;
  late PageController _anniversaryPageController;

  int _currentOfficerIndex = 0;
  int _currentBirthdayIndex = 0;
  int _currentAnniversaryIndex = 0;

  Timer? _officerTimer;
  Timer? _birthdayTimer;
  Timer? _anniversaryTimer;

  List<Member> _organizationMembers = [];
  List<Member> _todayBirthdays = [];
  List<Member> _todayAnniversaries = [];
  bool _isLoadingData = false;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 5, vsync: this);
    _officerPageController = PageController();
    _birthdayPageController = PageController();
    _anniversaryPageController = PageController();

    // Load organization data
    WidgetsBinding.instance.addPostFrameCallback((_) {
      _loadOrganizationData();
    });
  }

  Future<void> _loadOrganizationData() async {
    setState(() {
      _isLoadingData = true;
    });

    try {
      final memberProvider = context.read<MemberProvider>();

      // Load organization members
      await memberProvider.loadMembers(organisationId: widget.organizationId);
      _organizationMembers = memberProvider.members;

      // Load today's birthdays and anniversaries
      _todayBirthdays = await memberProvider.getTodayBirthdays(
        organisationId: widget.organizationId,
      );
      _todayAnniversaries = await memberProvider.getTodayAnniversaries(
        organisationId: widget.organizationId,
      );

      setState(() {
        _isLoadingData = false;
      });

      // Start auto-scroll after data is loaded
      _startAutoScroll();
    } catch (e) {
      setState(() {
        _isLoadingData = false;
      });
    }
  }

  void _startAutoScroll() {
    // Only start timers if they're not already running
    if (_officerTimer?.isActive ?? false) return;

    // Officer auto-scroll - reduced frequency to reduce main thread work
    final otherOfficers = _getOtherOfficers();
    if (otherOfficers.isNotEmpty) {
      _officerTimer = Timer.periodic(const Duration(seconds: 5), (timer) {
        if (!mounted) {
          timer.cancel();
          return;
        }
        final maxPages = ((otherOfficers.length + 1) / 2).ceil();
        final nextPage = (_currentOfficerIndex + 1) % maxPages;
        if (_officerPageController.hasClients) {
          _officerPageController.animateToPage(
            nextPage,
            duration: const Duration(milliseconds: 300), // Faster animation
            curve: Curves.easeInOut,
          );
        }
      });
    }

    // Birthday auto-scroll - reduced frequency
    if (_todayBirthdays.isNotEmpty) {
      _birthdayTimer = Timer.periodic(const Duration(seconds: 6), (timer) {
        if (!mounted) {
          timer.cancel();
          return;
        }
        final nextPage = (_currentBirthdayIndex + 1) % _todayBirthdays.length;
        if (_birthdayPageController.hasClients) {
          _birthdayPageController.animateToPage(
            nextPage,
            duration: const Duration(milliseconds: 250), // Faster animation
            curve: Curves.easeInOut,
          );
        }
      });
    }

    // Anniversary auto-scroll - reduced frequency
    if (_todayAnniversaries.isNotEmpty) {
      _anniversaryTimer = Timer.periodic(const Duration(seconds: 6), (timer) {
        if (!mounted) {
          timer.cancel();
          return;
        }
        final nextPage =
            (_currentAnniversaryIndex + 1) % _todayAnniversaries.length;
        if (_anniversaryPageController.hasClients) {
          _anniversaryPageController.animateToPage(
            nextPage,
            duration: const Duration(milliseconds: 250), // Faster animation
            curve: Curves.easeInOut,
          );
        }
      });
    }
  }

  void _resetOfficerTimer() {
    _officerTimer?.cancel();
    _officerTimer = Timer.periodic(const Duration(seconds: 3), (timer) {
      if (!mounted) {
        timer.cancel();
        return;
      }
      final maxPages = ((_getOtherOfficers().length + 1) / 2).ceil();
      final nextPage = (_currentOfficerIndex + 1) % maxPages;
      if (_officerPageController.hasClients) {
        _officerPageController.animateToPage(
          nextPage,
          duration: const Duration(milliseconds: 300),
          curve: Curves.easeInOut,
        );
      }
    });
  }

  void _resetBirthdayTimer() {
    _birthdayTimer?.cancel();
    _birthdayTimer = Timer.periodic(const Duration(seconds: 4), (timer) {
      if (!mounted) {
        timer.cancel();
        return;
      }
      const todayBirthdays = [
        {'name': 'Rahul Mehta', 'avatar': '🎂'},
        {'name': 'Sneha Jain', 'avatar': '🍰'},
        {'name': 'Arjun Kapoor', 'avatar': '🎈'},
        {'name': 'Kavya Singh', 'avatar': '🎊'},
      ];
      final nextPage = (_currentBirthdayIndex + 1) % todayBirthdays.length;
      if (_birthdayPageController.hasClients) {
        _birthdayPageController.animateToPage(
          nextPage,
          duration: const Duration(milliseconds: 300),
          curve: Curves.easeInOut,
        );
      }
    });
  }

  void _resetAnniversaryTimer() {
    _anniversaryTimer?.cancel();
    _anniversaryTimer = Timer.periodic(const Duration(seconds: 4), (timer) {
      if (!mounted) {
        timer.cancel();
        return;
      }
      const todayAnniversaries = [
        {'name': 'Suresh & Meena Kumar', 'avatar': '💕'},
        {'name': 'Dev & Priya Sharma', 'avatar': '💑'},
        {'name': 'Amit & Riya Gupta', 'avatar': '💖'},
      ];
      final nextPage =
          (_currentAnniversaryIndex + 1) % todayAnniversaries.length;
      if (_anniversaryPageController.hasClients) {
        _anniversaryPageController.animateToPage(
          nextPage,
          duration: const Duration(milliseconds: 300),
          curve: Curves.easeInOut,
        );
      }
    });
  }

  @override
  void dispose() {
    _officerTimer?.cancel();
    _birthdayTimer?.cancel();
    _anniversaryTimer?.cancel();
    _tabController.dispose();
    _officerPageController.dispose();
    _birthdayPageController.dispose();
    _anniversaryPageController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    // Cache theme values for better performance
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final scaffoldBg = isDark
        ? const Color(0xFF101922)
        : const Color(0xFFF6F7F8);
    final textColor = isDark
        ? const Color(0xFFF9FAFB)
        : const Color(0xFF374151);
    final borderColor = isDark
        ? const Color(0xFF374151)
        : const Color(0xFFD1D5DB);
    final hintColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);

    return Scaffold(
      body: SafeArea(
        child: Column(
          children: [
            // Header with organization name and back button
            Container(
              decoration: BoxDecoration(
                color: scaffoldBg,
                border: Border(bottom: BorderSide(color: borderColor)),
              ),
              child: Padding(
                padding: const EdgeInsets.symmetric(
                  horizontal: 16.0,
                  vertical: 12.0,
                ),
                child: Row(
                  children: [
                    IconButton(
                      onPressed: () => Navigator.of(context).pop(),
                      icon: Icon(Icons.arrow_back, color: textColor),
                    ),
                    Expanded(
                      child: Text(
                        widget.organizationName,
                        textAlign: TextAlign.center,
                        style: TextStyle(
                          fontSize: 18,
                          fontWeight: FontWeight.bold,
                          color: textColor,
                        ),
                      ),
                    ),
                    // Empty space to balance the left icon
                    const SizedBox(width: 48),
                  ],
                ),
              ),
            ),
            // Tab content
            Expanded(
              child: TabBarView(
                controller: _tabController,
                children: [
                  _buildHomeTab(),
                  MemberListPage(
                    tabController: _tabController,
                    organizationId: widget.organizationId,
                  ),
                  _buildEventsTab(),
                  _buildBusinessesTab(),
                  _buildProfileTab(),
                ],
              ),
            ),
          ],
        ),
      ),

      // Bottom Tab Bar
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
            Tab(icon: FaIcon(FontAwesomeIcons.house), text: 'Home'),
            Tab(icon: FaIcon(FontAwesomeIcons.users), text: 'Members'),
            Tab(icon: FaIcon(FontAwesomeIcons.calendarDays), text: 'Events'),
            Tab(icon: FaIcon(FontAwesomeIcons.building), text: 'Businesses'),
            Tab(icon: FaIcon(FontAwesomeIcons.user), text: 'Profile'),
          ],
          labelColor: const Color(0xFF137FEC),
          unselectedLabelColor: hintColor,
        ),
      ),
    );
  }

  Widget _buildHomeTab() {
    // Cache theme values locally for this method
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark ? Colors.white : const Color(0xFF111827);
    final subtitleColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);
    final fillColor = isDark
        ? const Color(0xFF374151)
        : const Color(0xFFF3F4F6);

    return DefaultTabController(
      length: 2,
      child: Scaffold(
        body: RefreshIndicator(
          onRefresh: () async {
            await _loadOrganizationData();
          },
          child: SingleChildScrollView(
            physics: const AlwaysScrollableScrollPhysics(),
            padding: const EdgeInsets.all(16.0),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                // Designated Officers Section
                Text(
                  'Designated Officers',
                  style: TextStyle(
                    fontSize: 20,
                    fontWeight: FontWeight.bold,
                    color: textColor,
                  ),
                ),
                const SizedBox(height: 16),

                // President and Secretary (Prominent Display)
                Row(
                  children: [
                    Expanded(
                      child: _buildOfficerCard(
                        'President',
                        _getPresidentName(),
                        '🧑‍💼',
                      ),
                    ),
                    const SizedBox(width: 12),
                    Expanded(
                      child: _buildOfficerCard(
                        'Secretary',
                        _getSecretaryName(),
                        '👩‍💼',
                      ),
                    ),
                  ],
                ),

                const SizedBox(height: 16),

                // Other Officers Slider
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text(
                      'Other Officers',
                      style: TextStyle(
                        fontSize: 16,
                        fontWeight: FontWeight.w600,
                        color: textColor,
                      ),
                    ),
                    Text(
                      '${_currentOfficerIndex + 1} / ${((_getOtherOfficers().length + 1) / 2).ceil()}',
                      style: TextStyle(fontSize: 12, color: subtitleColor),
                    ),
                  ],
                ),
                const SizedBox(height: 8),

                SizedBox(
                  height: 240,
                  child: RepaintBoundary(
                    // Isolate repaints for better performance
                    child: PageView.builder(
                      controller: _officerPageController,
                      onPageChanged: (index) {
                        setState(() {
                          _currentOfficerIndex = index;
                        });
                        // Reset timer when user manually changes page
                        _resetOfficerTimer();
                      },
                      itemCount: ((_getOtherOfficers().length + 1) / 2).ceil(),
                      itemBuilder: (context, pageIndex) {
                        final officers = _getOtherOfficers();
                        final firstIndex = pageIndex * 2;
                        final secondIndex = firstIndex + 1;

                        return Padding(
                          padding: const EdgeInsets.symmetric(horizontal: 16.0),
                          child: Row(
                            children: [
                              Expanded(
                                child: RepaintBoundary(
                                  // Isolate individual cards
                                  child: _buildOfficerCard(
                                    officers[firstIndex]['designation']!,
                                    officers[firstIndex]['name']!,
                                    officers[firstIndex]['avatar']!,
                                    isCompact: true,
                                  ),
                                ),
                              ),
                              const SizedBox(width: 12),
                              Expanded(
                                child: secondIndex < officers.length
                                    ? RepaintBoundary(
                                        // Isolate individual cards
                                        child: _buildOfficerCard(
                                          officers[secondIndex]['designation']!,
                                          officers[secondIndex]['name']!,
                                          officers[secondIndex]['avatar']!,
                                          isCompact: true,
                                        ),
                                      )
                                    : const SizedBox.shrink(),
                              ),
                            ],
                          ),
                        );
                      },
                    ),
                  ),
                ),

                const SizedBox(height: 24),

                // Birthday and Anniversary Tabs
                Container(
                  decoration: BoxDecoration(
                    color: fillColor,
                    borderRadius: BorderRadius.circular(8),
                  ),
                  child: TabBar(
                    indicatorSize: TabBarIndicatorSize.tab,
                    indicator: const BoxDecoration(color: Color(0xFF137FEC)),
                    labelColor: Colors.white,
                    unselectedLabelColor: subtitleColor,
                    tabs: const [
                      Tab(text: 'Birthdays'),
                      Tab(text: 'Anniversaries'),
                    ],
                  ),
                ),

                const SizedBox(height: 16),

                // Tab Content - Fixed height container for TabBarView
                SizedBox(
                  height: 400,
                  child: TabBarView(
                    children: [
                      _buildBirthdaySlider(),
                      _buildAnniversarySlider(),
                    ],
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _buildOfficerCard(
    String designation,
    String name,
    String avatar, {
    bool isCompact = false,
  }) {
    // Cache theme values for this method
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark ? Colors.white : const Color(0xFF111827);

    return Card(
      elevation: 2,
      child: Padding(
        padding: EdgeInsets.all(isCompact ? 8.0 : 12.0),
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            CircleAvatar(
              radius: isCompact ? 42 : 60,
              backgroundColor: const Color(0xFF137FEC),
              child: Text(
                avatar,
                style: TextStyle(fontSize: isCompact ? 33 : 48),
              ),
            ),
            SizedBox(height: isCompact ? 4 : 8),
            Text(
              designation,
              textAlign: TextAlign.center,
              style: TextStyle(
                fontSize: isCompact ? 14 : 24,
                fontWeight: FontWeight.w600,
                color: const Color(0xFF137FEC),
              ),
            ),
            SizedBox(height: isCompact ? 2 : 4),
            Text(
              name,
              textAlign: TextAlign.center,
              style: TextStyle(fontSize: isCompact ? 20 : 22, color: textColor),
            ),
          ],
        ),
      ),
    );
  }

  List<Map<String, String>> _getOtherOfficers() {
    // Get real officers from organization members, excluding President and Secretary
    final officers = _organizationMembers
        .where((member) {
          final type = member.type?.toLowerCase() ?? '';
          return type != 'president' && type != 'secretary' && type.isNotEmpty;
        })
        .map((member) {
          String avatar;
          switch (member.type?.toLowerCase()) {
            case 'treasurer':
              avatar = '💰';
              break;
            case 'vice president':
              avatar = '👨‍💼';
              break;
            case 'joint secretary':
              avatar = '📝';
              break;
            default:
              avatar = '👤';
          }
          return {
            'designation': member.type ?? 'Member',
            'name': member.name,
            'avatar': avatar,
          };
        })
        .toList();

    // Return fallback if no real officers found
    if (officers.isEmpty) {
      return [
        {'designation': 'Treasurer', 'name': 'Amit Gupta', 'avatar': '💰'},
        {
          'designation': 'Vice President',
          'name': 'Sunita Verma',
          'avatar': '👨‍💼',
        },
        {
          'designation': 'Joint Secretary',
          'name': 'Rohit Singh',
          'avatar': '📝',
        },
      ];
    }

    return officers;
  }

  String _getPresidentName() {
    final president = _organizationMembers.firstWhere(
      (member) => member.type?.toLowerCase() == 'president',
      orElse: () => Member(
        id: 0,
        firstName: 'Rajesh',
        lastName: 'Kumar',
        name: 'Rajesh Kumar',
        email: '',
        phone: '',
        whatsApp: '',
        address: '',
        city: '',
        state: '',
        country: '',
        pincode: '',
        occupation: '',
        isActive: true,
        createdOn: DateTime.now(),
      ),
    );
    return president.name;
  }

  String _getSecretaryName() {
    final secretary = _organizationMembers.firstWhere(
      (member) => member.type?.toLowerCase() == 'secretary',
      orElse: () => Member(
        id: 0,
        firstName: 'Priya',
        lastName: 'Sharma',
        name: 'Priya Sharma',
        email: '',
        phone: '',
        whatsApp: '',
        address: '',
        city: '',
        state: '',
        country: '',
        pincode: '',
        occupation: '',
        isActive: true,
        createdOn: DateTime.now(),
      ),
    );
    return secretary.name;
  }

  Widget _buildBirthdaySlider() {
    // Cache theme values for this method
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark ? Colors.white : const Color(0xFF111827);
    final subtitleColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);

    // Use real birthday data or fallback
    final birthdayMembers = _todayBirthdays.isNotEmpty
        ? _todayBirthdays
        : [
            Member(
              id: 1,
              firstName: 'Rahul',
              lastName: 'Mehta',
              name: 'Rahul Mehta',
              email: 'rahul@email.com',
              phone: '+91-98765-43210',
              whatsApp: '+91-98765-43210',
              address: 'Sample Address',
              city: 'Mathura',
              state: 'UP',
              country: 'India',
              pincode: '281001',
              occupation: 'Business',
              isActive: true,
              createdOn: DateTime.now(),
            ),
          ];

    return Column(
      children: [
        Row(
          mainAxisAlignment: MainAxisAlignment.spaceBetween,
          children: [
            Text(
              'Today\'s Birthdays 🎂',
              style: TextStyle(
                fontSize: 14,
                fontWeight: FontWeight.w600,
                color: textColor,
              ),
            ),
            Text(
              '${_currentBirthdayIndex + 1} / ${birthdayMembers.length}',
              style: TextStyle(fontSize: 12, color: subtitleColor),
            ),
          ],
        ),
        const SizedBox(height: 8),
        SizedBox(
          height: 280,
          child: RepaintBoundary(
            // Isolate repaints
            child: PageView.builder(
              controller: _birthdayPageController,
              onPageChanged: (index) {
                setState(() {
                  _currentBirthdayIndex = index;
                });
                // Reset timer when user manually changes page
                _resetBirthdayTimer();
              },
              itemCount: birthdayMembers.length,
              itemBuilder: (context, index) {
                final member = birthdayMembers[index];
                return Padding(
                  padding: const EdgeInsets.symmetric(horizontal: 60.0),
                  child: RepaintBoundary(
                    // Isolate individual cards
                    child: Card(
                      elevation: 2,
                      child: Padding(
                        padding: const EdgeInsets.fromLTRB(8.0, 1.2, 8.0, 1.2),
                        child: Column(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            CircleAvatar(
                              radius: 50,
                              backgroundColor: Colors.orange,
                              backgroundImage: member.memberPhoto != null
                                  ? NetworkImage(member.memberPhoto!)
                                  : null,
                              child: member.memberPhoto == null
                                  ? Text(
                                      '🎂',
                                      style: const TextStyle(fontSize: 40),
                                    )
                                  : null,
                            ),
                            const SizedBox(height: 8),
                            Text(
                              member.name,
                              textAlign: TextAlign.center,
                              style: TextStyle(
                                fontSize: 24,
                                fontWeight: FontWeight.w600,
                                color: textColor,
                              ),
                            ),
                            const SizedBox(height: 4),
                            Text(
                              'Birthday Today!',
                              textAlign: TextAlign.center,
                              style: TextStyle(
                                fontSize: 10,
                                color: subtitleColor,
                              ),
                            ),
                            const SizedBox(height: 4),
                            Icon(Icons.cake, color: Colors.orange, size: 16),
                          ],
                        ),
                      ),
                    ),
                  ),
                );
              },
            ),
          ),
        ),
      ],
    );
  }

  Widget _buildAnniversarySlider() {
    // Cache theme values for this method
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark ? Colors.white : const Color(0xFF111827);
    final subtitleColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);

    // Use real anniversary data or fallback
    final anniversaryMembers = _todayAnniversaries.isNotEmpty
        ? _todayAnniversaries
        : [
            Member(
              id: 1,
              firstName: 'Suresh',
              lastName: 'Kumar',
              name: 'Suresh Kumar',
              spouseName: 'Meena Kumar',
              email: 'suresh@email.com',
              phone: '+91-98765-43210',
              whatsApp: '+91-98765-43210',
              address: 'Sample Address',
              city: 'Mathura',
              state: 'UP',
              country: 'India',
              pincode: '281001',
              occupation: 'Business',
              isActive: true,
              createdOn: DateTime.now(),
            ),
          ];

    return Column(
      children: [
        Row(
          mainAxisAlignment: MainAxisAlignment.spaceBetween,
          children: [
            Text(
              'Today\'s Anniversaries 💕',
              style: TextStyle(
                fontSize: 14,
                fontWeight: FontWeight.w600,
                color: textColor,
              ),
            ),
            Text(
              '${_currentAnniversaryIndex + 1} / ${anniversaryMembers.length}',
              style: TextStyle(fontSize: 12, color: subtitleColor),
            ),
          ],
        ),
        const SizedBox(height: 8),
        SizedBox(
          height: 280,
          child: RepaintBoundary(
            // Isolate repaints
            child: PageView.builder(
              controller: _anniversaryPageController,
              onPageChanged: (index) {
                setState(() {
                  _currentAnniversaryIndex = index;
                });
                // Reset timer when user manually changes page
                _resetAnniversaryTimer();
              },
              itemCount: anniversaryMembers.length,
              itemBuilder: (context, index) {
                final member = anniversaryMembers[index];
                final coupleNames = member.spouseName != null
                    ? '${member.name} & ${member.spouseName}'
                    : member.name;

                return Padding(
                  padding: const EdgeInsets.symmetric(horizontal: 60.0),
                  child: RepaintBoundary(
                    // Isolate individual cards
                    child: Card(
                      elevation: 2,
                      child: Padding(
                        padding: const EdgeInsets.fromLTRB(8.0, 1.2, 8.0, 1.2),
                        child: Column(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            CircleAvatar(
                              radius: 50,
                              backgroundColor: Colors.pink,
                              backgroundImage: member.memberPhoto != null
                                  ? NetworkImage(member.memberPhoto!)
                                  : null,
                              child: member.memberPhoto == null
                                  ? Text(
                                      '💕',
                                      style: const TextStyle(fontSize: 40),
                                    )
                                  : null,
                            ),
                            const SizedBox(height: 8),
                            Text(
                              coupleNames,
                              textAlign: TextAlign.center,
                              style: TextStyle(
                                fontSize: 22,
                                fontWeight: FontWeight.w600,
                                color: textColor,
                              ),
                            ),
                            const SizedBox(height: 4),
                            Text(
                              'Anniversary Today!',
                              textAlign: TextAlign.center,
                              style: TextStyle(
                                fontSize: 10,
                                color: subtitleColor,
                              ),
                            ),
                            const SizedBox(height: 4),
                            Icon(Icons.favorite, color: Colors.pink, size: 16),
                          ],
                        ),
                      ),
                    ),
                  ),
                );
              },
            ),
          ),
        ),
      ],
    );
  }

  Widget _buildEventsTab() {
    // Cache theme values and expensive operations
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark ? Colors.white : const Color(0xFF111827);
    final subtitleColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);

    // Pre-calculate dates to avoid repeated DateTime operations
    final eventDates = List.generate(
      5,
      (index) =>
          DateTime.now().add(Duration(days: index)).toString().split(' ')[0],
    );

    return Scaffold(
      body: RefreshIndicator(
        onRefresh: () async {
          await _loadOrganizationData();
        },
        child: Padding(
          padding: const EdgeInsets.all(16.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Events',
                style: TextStyle(
                  fontSize: 24,
                  fontWeight: FontWeight.bold,
                  color: textColor,
                ),
              ),
              const SizedBox(height: 16),
              Expanded(
                child: ListView.builder(
                  itemCount: 5,
                  itemBuilder: (context, index) {
                    return Card(
                      child: Padding(
                        padding: const EdgeInsets.all(16.0),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              'Event ${index + 1}',
                              style: TextStyle(
                                fontSize: 18,
                                fontWeight: FontWeight.w600,
                                color: textColor,
                              ),
                            ),
                            const SizedBox(height: 8),
                            Text(
                              'Date: ${eventDates[index]}', // Use pre-calculated date
                              style: TextStyle(color: subtitleColor),
                            ),
                            const SizedBox(height: 8),
                            Text(
                              'Join us for this exciting event organized by ${widget.organizationName}.',
                              style: TextStyle(color: subtitleColor),
                            ),
                          ],
                        ),
                      ),
                    );
                  },
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildBusinessesTab() {
    // Cache theme values for this method
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark ? Colors.white : const Color(0xFF111827);
    final subtitleColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);
    final iconColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);

    return Scaffold(
      body: RefreshIndicator(
        onRefresh: () async {
          await _loadOrganizationData();
        },
        child: Padding(
          padding: const EdgeInsets.all(16.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Businesses',
                style: TextStyle(
                  fontSize: 24,
                  fontWeight: FontWeight.bold,
                  color: textColor,
                ),
              ),
              const SizedBox(height: 16),
              Expanded(
                child: ListView.builder(
                  itemCount: 8,
                  itemBuilder: (context, index) {
                    return Card(
                      child: ListTile(
                        leading: const CircleAvatar(
                          backgroundColor: Color(0xFF137FEC),
                          child: Icon(Icons.store, color: Colors.white),
                        ),
                        title: Text(
                          'Business ${index + 1}',
                          style: TextStyle(color: textColor),
                        ),
                        subtitle: Text(
                          'Partner Business',
                          style: TextStyle(color: subtitleColor),
                        ),
                        trailing: Icon(
                          Icons.arrow_forward_ios,
                          size: 16,
                          color: iconColor,
                        ),
                      ),
                    );
                  },
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildProfileTab() {
    // Cache theme values for this method
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark ? Colors.white : const Color(0xFF111827);

    return Scaffold(
      body: RefreshIndicator(
        onRefresh: () async {
          await _loadOrganizationData();
        },
        child: SingleChildScrollView(
          physics: const AlwaysScrollableScrollPhysics(),
          padding: const EdgeInsets.all(16.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Organization Profile',
                style: TextStyle(
                  fontSize: 24,
                  fontWeight: FontWeight.bold,
                  color: textColor,
                ),
              ),
              const SizedBox(height: 16),
              Card(
                child: Padding(
                  padding: const EdgeInsets.all(16.0),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        'Organization Details',
                        style: TextStyle(
                          fontSize: 18,
                          fontWeight: FontWeight.w600,
                          color: textColor,
                        ),
                      ),
                      const SizedBox(height: 16),
                      _buildProfileRow(
                        'Organization Name',
                        widget.organizationName,
                      ),
                      _buildProfileRow('Founded', '2020'),
                      _buildProfileRow('Location', 'Mathura, India'),
                      _buildProfileRow('Members', '150+'),
                      _buildProfileRow('Status', 'Active'),
                    ],
                  ),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildProfileRow(String label, String value) {
    // Cache theme values for this method
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final labelColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);
    final valueColor = isDark ? Colors.white : const Color(0xFF111827);

    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 8.0),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.spaceBetween,
        children: [
          Expanded(
            flex: 2,
            child: Text(
              label,
              style: TextStyle(fontSize: 14, color: labelColor),
            ),
          ),
          Expanded(
            flex: 3,
            child: Text(
              value,
              textAlign: TextAlign.right,
              style: TextStyle(
                fontSize: 14,
                fontWeight: FontWeight.w500,
                color: valueColor,
              ),
            ),
          ),
        ],
      ),
    );
  }
}
