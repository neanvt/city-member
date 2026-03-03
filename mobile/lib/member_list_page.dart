import 'package:flutter/material.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'package:provider/provider.dart';
import 'providers/member_provider.dart';
import 'models/member.dart';
import 'member_detail_page.dart';

class MemberListPage extends StatefulWidget {
  final TabController? tabController;
  final int? organizationId;

  const MemberListPage({super.key, this.tabController, this.organizationId});

  @override
  State<MemberListPage> createState() => _MemberListPageState();
}

class _MemberListPageState extends State<MemberListPage> {
  final TextEditingController _searchController = TextEditingController();
  bool _showSortDropdown = false;
  String _sortBy = 'Name';

  @override
  void initState() {
    super.initState();
    // Load members when widget initializes
    WidgetsBinding.instance.addPostFrameCallback((_) {
      context.read<MemberProvider>().loadMembers(
        organisationId: widget.organizationId,
      );
    });
  }

  void _performSearch(String query) {
    final memberProvider = context.read<MemberProvider>();

    if (query.isEmpty) {
      memberProvider.clearSearch();
    } else {
      memberProvider.searchMembers(query);
    }
  }

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final scaffoldBg = isDark
        ? const Color(0xFF101922)
        : const Color(0xFFF6F7F8);
    final cardBg = isDark ? const Color(0xFF374151) : Colors.white;
    final borderColor = isDark
        ? const Color(0xFF374151)
        : const Color(0xFFD1D5DB);
    final textColor = isDark
        ? const Color(0xFFF9FAFB)
        : const Color(0xFF374151);
    final subtitleColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);
    final hintColor = isDark
        ? const Color(0xFF6B7280)
        : const Color(0xFF9CA3AF);

    return Scaffold(
      backgroundColor: scaffoldBg,
      body: SafeArea(
        child: Column(
          children: [
            // Search and Sort Section
            Container(
              decoration: BoxDecoration(
                color: scaffoldBg,
                border: Border(bottom: BorderSide(color: borderColor)),
              ),
              child: Padding(
                padding: const EdgeInsets.all(16.0),
                child: Column(
                  children: [
                    // Search Bar
                    Container(
                      decoration: BoxDecoration(
                        color: cardBg,
                        borderRadius: BorderRadius.circular(25),
                        border: Border.all(color: Colors.transparent),
                      ),
                      child: TextField(
                        controller: _searchController,
                        onChanged: _performSearch,
                        decoration: InputDecoration(
                          hintText: 'Search by name...',
                          hintStyle: TextStyle(color: hintColor),
                          prefixIcon: FaIcon(
                            FontAwesomeIcons.magnifyingGlass,
                            color: hintColor,
                          ),
                          border: InputBorder.none,
                          contentPadding: const EdgeInsets.symmetric(
                            horizontal: 16,
                            vertical: 12,
                          ),
                          filled: true,
                          fillColor: Colors.transparent,
                        ),
                        style: TextStyle(color: textColor),
                      ),
                    ),
                    const SizedBox(height: 12),

                    // Sort Button
                    GestureDetector(
                      onTap: () => setState(
                        () => _showSortDropdown = !_showSortDropdown,
                      ),
                      child: Container(
                        padding: const EdgeInsets.symmetric(
                          horizontal: 16,
                          vertical: 12,
                        ),
                        decoration: BoxDecoration(
                          color: cardBg,
                          borderRadius: BorderRadius.circular(25),
                        ),
                        child: Row(
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            FaIcon(FontAwesomeIcons.sort, color: subtitleColor),
                            const SizedBox(width: 8),
                            Text(
                              'Sort by',
                              style: TextStyle(
                                fontSize: 14,
                                fontWeight: FontWeight.w500,
                                color: textColor,
                              ),
                            ),
                            const SizedBox(width: 8),
                            Text(
                              _sortBy,
                              style: TextStyle(
                                fontSize: 14,
                                color: subtitleColor,
                              ),
                            ),
                            const SizedBox(width: 4),
                            Icon(
                              _showSortDropdown
                                  ? Icons.arrow_drop_up
                                  : Icons.arrow_drop_down,
                              color: subtitleColor,
                            ),
                          ],
                        ),
                      ),
                    ),

                    // Sort Dropdown
                    if (_showSortDropdown)
                      Container(
                        margin: const EdgeInsets.only(top: 8),
                        decoration: BoxDecoration(
                          color: cardBg,
                          borderRadius: BorderRadius.circular(8),
                          boxShadow: [
                            BoxShadow(
                              color: Colors.black.withValues(alpha: 0.1),
                              blurRadius: 4,
                              offset: const Offset(0, 2),
                            ),
                          ],
                        ),
                        child: Column(
                          children: [
                            _buildSortOption('Name'),
                            _buildSortOption('Member ID'),
                            _buildSortOption('Designation'),
                          ],
                        ),
                      ),
                  ],
                ),
              ),
            ),

            // Member List
            Expanded(
              child: Consumer<MemberProvider>(
                builder: (context, provider, child) {
                  List<Member> members;

                  if (provider.hasSearched) {
                    members = provider.searchResults;
                  } else {
                    members = provider.members;
                  }

                  if (provider.isLoading) {
                    return const Center(child: CircularProgressIndicator());
                  }

                  if (members.isEmpty) {
                    return RefreshIndicator(
                      onRefresh: () async {
                        await provider.loadMembers(
                          organisationId: widget.organizationId,
                        );
                      },
                      child: SingleChildScrollView(
                        physics: const AlwaysScrollableScrollPhysics(),
                        child: SizedBox(
                          height: MediaQuery.of(context).size.height * 0.6,
                          child: Center(
                            child: Column(
                              mainAxisAlignment: MainAxisAlignment.center,
                              children: [
                                Icon(
                                  Icons.people_outline,
                                  size: 64,
                                  color: subtitleColor,
                                ),
                                const SizedBox(height: 16),
                                Text(
                                  'No members found',
                                  style: TextStyle(
                                    fontSize: 16,
                                    color: subtitleColor,
                                  ),
                                ),
                                if (provider.error.isNotEmpty) ...[
                                  const SizedBox(height: 8),
                                  Text(
                                    provider.error,
                                    style: TextStyle(
                                      fontSize: 12,
                                      color: subtitleColor,
                                    ),
                                    textAlign: TextAlign.center,
                                  ),
                                ],
                              ],
                            ),
                          ),
                        ),
                      ),
                    );
                  }

                  return RefreshIndicator(
                    onRefresh: () async {
                      await provider.loadMembers(
                        organisationId: widget.organizationId,
                      );
                    },
                    child: ListView.builder(
                      itemCount: members.length,
                      addAutomaticKeepAlives: false, // Performance optimization
                      addRepaintBoundaries:
                          true, // Isolate repaints for better performance
                      itemBuilder: (context, index) {
                        final member = members[index];
                        return Padding(
                          padding: const EdgeInsets.symmetric(
                            horizontal: 16,
                            vertical: 6,
                          ),
                          child: Container(
                            decoration: BoxDecoration(
                              color: cardBg,
                              borderRadius: BorderRadius.circular(12),
                              boxShadow: [
                                BoxShadow(
                                  color: Colors.black.withValues(alpha: 0.05),
                                  blurRadius: 2,
                                  offset: const Offset(0, 1),
                                ),
                              ],
                            ),
                            child: Material(
                              color: Colors.transparent,
                              child: InkWell(
                                borderRadius: BorderRadius.circular(12),
                                onTap: () {
                                  Navigator.of(context).push(
                                    MaterialPageRoute(
                                      builder: (context) => MemberDetailPage(
                                        memberName: member.name,
                                        memberId: 'M-${member.id}',
                                        designation: member.type ?? 'Member',
                                        address:
                                            member.address ??
                                            'Address not available',
                                        spouseName: member.spouseName,
                                        spousePhoto: member.spousePhoto,
                                        memberPhoto: member.memberPhoto,
                                        dateOfBirth:
                                            member.dateOfBirth
                                                ?.toString()
                                                .split(' ')[0] ??
                                            'Date not available',
                                        dateOfMarriage: member.dateOfMarriage
                                            ?.toString()
                                            .split(' ')[0],
                                        occupation: member.occupation,
                                        businessName: member.businessName,
                                        committee: 'General',
                                        phoneNumber: member.phone,
                                        whatsappNumber: member.whatsApp,
                                        showSpouseInfo:
                                            member.spouseName != null,
                                      ),
                                    ),
                                  );
                                },
                                child: Padding(
                                  padding: const EdgeInsets.all(16),
                                  child: Row(
                                    children: [
                                      // Member Avatar
                                      CircleAvatar(
                                        radius: 24,
                                        backgroundImage:
                                            member.memberPhoto != null
                                            ? NetworkImage(member.memberPhoto!)
                                            : null,
                                        child: member.memberPhoto == null
                                            ? Text(
                                                member.firstName[0]
                                                    .toUpperCase(),
                                                style: TextStyle(
                                                  fontSize: 18,
                                                  fontWeight: FontWeight.bold,
                                                  color: textColor,
                                                ),
                                              )
                                            : null,
                                      ),
                                      const SizedBox(width: 16),

                                      // Member Info
                                      Expanded(
                                        child: Column(
                                          crossAxisAlignment:
                                              CrossAxisAlignment.start,
                                          children: [
                                            Text(
                                              member.name,
                                              style: TextStyle(
                                                fontSize: 16,
                                                fontWeight: FontWeight.w600,
                                                color: textColor,
                                              ),
                                            ),
                                            const SizedBox(height: 4),
                                            Text(
                                              'ID: M-${member.id} • ${member.occupation}',
                                              style: TextStyle(
                                                fontSize: 14,
                                                color: subtitleColor,
                                              ),
                                            ),
                                          ],
                                        ),
                                      ),

                                      // Role Badge with FontAwesome icon
                                      Container(
                                        padding: const EdgeInsets.symmetric(
                                          horizontal: 12,
                                          vertical: 6,
                                        ),
                                        decoration: BoxDecoration(
                                          color: _getRoleColor(
                                            member.type ?? 'Member',
                                          ).withValues(alpha: 0.1),
                                          borderRadius: BorderRadius.circular(
                                            12,
                                          ),
                                        ),
                                        child: Row(
                                          mainAxisSize: MainAxisSize.min,
                                          children: [
                                            FaIcon(
                                              _getRoleIcon(
                                                member.type ?? 'Member',
                                              ),
                                              size: 12,
                                              color: _getRoleColor(
                                                member.type ?? 'Member',
                                              ),
                                            ),
                                            const SizedBox(width: 4),
                                            Text(
                                              member.type ?? 'Member',
                                              style: TextStyle(
                                                fontSize: 12,
                                                fontWeight: FontWeight.w500,
                                                color: _getRoleColor(
                                                  member.type ?? 'Member',
                                                ),
                                              ),
                                            ),
                                          ],
                                        ),
                                      ),
                                    ],
                                  ),
                                ),
                              ),
                            ),
                          ),
                        );
                      },
                    ),
                  );
                },
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildSortOption(String option) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark
        ? const Color(0xFFF9FAFB)
        : const Color(0xFF374151);

    return InkWell(
      onTap: () {
        setState(() {
          _sortBy = option;
          _showSortDropdown = false;
        });
      },
      child: Container(
        width: double.infinity,
        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
        child: Text(option, style: TextStyle(fontSize: 14, color: textColor)),
      ),
    );
  }

  Color _getRoleColor(String role) {
    switch (role) {
      case 'President':
        return Colors.blue;
      case 'Secretary':
        return Colors.green;
      case 'Treasurer':
        return Colors.amber.shade600;
      default:
        return Colors.grey;
    }
  }

  IconData _getRoleIcon(String role) {
    switch (role) {
      case 'President':
        return FontAwesomeIcons.crown;
      case 'Secretary':
        return FontAwesomeIcons.userTie;
      case 'Treasurer':
        return FontAwesomeIcons.moneyBillWave;
      default:
        return FontAwesomeIcons.user;
    }
  }
}
