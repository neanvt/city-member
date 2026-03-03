import 'package:flutter/material.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'package:provider/provider.dart';
import 'providers/organisation_provider.dart';
import 'providers/business_provider.dart';
import 'models/organisation.dart';
import 'models/business.dart';
import 'organization_detail_tabs.dart';
import 'business_detail_page.dart';

class OrganizationsPage extends StatefulWidget {
  final String? selectedCity;

  const OrganizationsPage({super.key, this.selectedCity});

  @override
  State<OrganizationsPage> createState() => _OrganizationsPageState();
}

class _OrganizationsPageState extends State<OrganizationsPage>
    with SingleTickerProviderStateMixin {
  final TextEditingController _searchController = TextEditingController();
  late TabController _tabController;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 2, vsync: this);
    // Load data when widget initializes
    WidgetsBinding.instance.addPostFrameCallback((_) {
      context.read<OrganisationProvider>().loadOrganisations();
      context.read<BusinessProvider>().loadBusinesses(
        city: widget.selectedCity,
      );
    });
  }

  @override
  void dispose() {
    _tabController.dispose();
    _searchController.dispose();
    super.dispose();
  }

  void _performSearch(String query) {
    final organisationProvider = context.read<OrganisationProvider>();
    final businessProvider = context.read<BusinessProvider>();

    if (query.isEmpty) {
      organisationProvider.clearSearch();
      businessProvider.clearSearch();
    } else {
      organisationProvider.searchOrganisations(query);
      businessProvider.searchBusinesses(query, city: widget.selectedCity);
    }
  }

  @override
  Widget build(BuildContext context) {
    // Cache theme values to avoid repeated Theme.of(context) calls
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final scaffoldBg = Theme.of(context).scaffoldBackgroundColor;
    final textColor = isDark
        ? const Color(0xFFF9FAFB)
        : const Color(0xFF374151);
    final borderColor = isDark
        ? const Color(0xFF374151)
        : const Color(0xFFD1D5DB);
    final hintColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);
    final fillColor = isDark
        ? const Color(0xFF374151)
        : const Color(0xFFF3F4F6);
    final cardBg = isDark ? const Color(0xFF374151) : Colors.white;
    final subtitleColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);

    return Scaffold(
      body: SafeArea(
        child: Column(
          children: [
            // Header
            Container(
              decoration: BoxDecoration(
                color: scaffoldBg,
                border: Border(bottom: BorderSide(color: borderColor)),
              ),
              child: Padding(
                padding: const EdgeInsets.all(16.0),
                child: Row(
                  children: [
                    IconButton(
                      onPressed: () => Navigator.of(context).pop(),
                      icon: Icon(Icons.arrow_back, color: textColor),
                    ),
                    Expanded(
                      child: Column(
                        children: [
                          Text(
                            widget.selectedCity != null
                                ? 'Directory in ${widget.selectedCity}'
                                : 'Directory',
                            textAlign: TextAlign.center,
                            style: TextStyle(
                              fontSize: 18,
                              fontWeight: FontWeight.bold,
                              color: textColor,
                            ),
                          ),
                          if (widget.selectedCity != null)
                            const SizedBox(height: 4),
                          if (widget.selectedCity != null)
                            Text(
                              'Organizations and Businesses',
                              textAlign: TextAlign.center,
                              style: TextStyle(
                                fontSize: 12,
                                color: subtitleColor,
                              ),
                            ),
                        ],
                      ),
                    ),
                    const SizedBox(width: 48), // For balance
                  ],
                ),
              ),
            ),

            // Tab Bar
            Container(
              decoration: BoxDecoration(
                color: scaffoldBg,
                border: Border(bottom: BorderSide(color: borderColor)),
              ),
              child: TabBar(
                controller: _tabController,
                tabs: const [
                  Tab(text: 'Organizations'),
                  Tab(text: 'Businesses'),
                ],
                labelColor: textColor,
                unselectedLabelColor: subtitleColor,
                indicatorColor: const Color(0xFF137FEC),
              ),
            ),

            // Search Bar
            Container(
              decoration: BoxDecoration(
                color: scaffoldBg,
                border: Border(bottom: BorderSide(color: borderColor)),
              ),
              child: Padding(
                padding: const EdgeInsets.all(16.0),
                child: TextField(
                  controller: _searchController,
                  onChanged: _performSearch,
                  decoration: InputDecoration(
                    hintText: 'Search by name, location, or category...',
                    hintStyle: TextStyle(color: hintColor),
                    filled: true,
                    fillColor: fillColor,
                    border: OutlineInputBorder(
                      borderRadius: BorderRadius.circular(9999),
                      borderSide: BorderSide.none,
                    ),
                    prefixIcon: FaIcon(
                      FontAwesomeIcons.magnifyingGlass,
                      color: hintColor,
                    ),
                    contentPadding: const EdgeInsets.symmetric(
                      horizontal: 16,
                      vertical: 12,
                    ),
                  ),
                ),
              ),
            ),

            // Tab Bar View
            Expanded(
              child: TabBarView(
                controller: _tabController,
                children: [
                  _buildOrganizationsTab(cardBg, textColor, subtitleColor),
                  _buildBusinessesTab(cardBg, textColor, subtitleColor),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildOrganizationsTab(
    Color cardBg,
    Color textColor,
    Color subtitleColor,
  ) {
    return Consumer<OrganisationProvider>(
      builder: (context, provider, child) {
        List<Organisation> organisations;

        if (provider.hasSearched) {
          organisations = provider.searchResults;
        } else {
          organisations = provider.organisations;
        }

        // Filter by selected city if provided
        if (widget.selectedCity != null && widget.selectedCity!.isNotEmpty) {
          organisations = organisations
              .where(
                (org) =>
                    org.city.toLowerCase() ==
                    widget.selectedCity!.toLowerCase(),
              )
              .toList();
        }

        if (provider.isLoading) {
          return const Center(child: CircularProgressIndicator());
        }

        if (organisations.isEmpty) {
          return RefreshIndicator(
            onRefresh: () async {
              await provider.loadOrganisations();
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
                        Icons.business_outlined,
                        size: 64,
                        color: subtitleColor,
                      ),
                      const SizedBox(height: 16),
                      Text(
                        'No organizations found',
                        style: TextStyle(fontSize: 16, color: subtitleColor),
                      ),
                      if (provider.error.isNotEmpty) ...[
                        const SizedBox(height: 8),
                        Text(
                          provider.error,
                          style: TextStyle(fontSize: 12, color: subtitleColor),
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
            await provider.loadOrganisations();
          },
          child: Padding(
            padding: const EdgeInsets.all(16.0),
            child: GridView.builder(
              gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
                crossAxisCount: 2,
                crossAxisSpacing: 12,
                mainAxisSpacing: 12,
                childAspectRatio: 1.2,
              ),
              itemCount: organisations.length,
              itemBuilder: (context, index) {
                final org = organisations[index];
                return InkWell(
                  onTap: () {
                    Navigator.of(context).push(
                      MaterialPageRoute(
                        builder: (context) => OrganizationDetailTabs(
                          organizationName: org.name,
                          organizationId: org.id,
                        ),
                      ),
                    );
                  },
                  child: Container(
                    decoration: BoxDecoration(
                      color: cardBg,
                      borderRadius: BorderRadius.circular(8),
                      boxShadow: const [
                        BoxShadow(
                          color: Colors.black12,
                          blurRadius: 4,
                          offset: Offset(0, 2),
                        ),
                      ],
                    ),
                    child: Padding(
                      padding: const EdgeInsets.all(16.0),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        mainAxisAlignment: MainAxisAlignment.center,
                        children: [
                          Text(
                            org.name,
                            style: TextStyle(
                              fontSize: 16,
                              fontWeight: FontWeight.w600,
                              color: textColor,
                            ),
                            maxLines: 2,
                            overflow: TextOverflow.ellipsis,
                          ),
                          const SizedBox(height: 4),
                          Text(
                            org.city,
                            style: TextStyle(
                              fontSize: 14,
                              color: subtitleColor,
                            ),
                          ),
                        ],
                      ),
                    ),
                  ),
                );
              },
            ),
          ),
        );
      },
    );
  }

  Widget _buildBusinessesTab(
    Color cardBg,
    Color textColor,
    Color subtitleColor,
  ) {
    return Consumer<BusinessProvider>(
      builder: (context, provider, child) {
        List<Business> businesses;

        if (provider.hasSearched) {
          businesses = provider.searchResults;
        } else {
          businesses = provider.businesses;
        }

        if (provider.isLoading) {
          return const Center(child: CircularProgressIndicator());
        }

        if (businesses.isEmpty) {
          return RefreshIndicator(
            onRefresh: () async {
              await provider.loadBusinesses(city: widget.selectedCity);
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
                        Icons.store_outlined,
                        size: 64,
                        color: subtitleColor,
                      ),
                      const SizedBox(height: 16),
                      Text(
                        'No businesses found',
                        style: TextStyle(fontSize: 16, color: subtitleColor),
                      ),
                      if (provider.error.isNotEmpty) ...[
                        const SizedBox(height: 8),
                        Text(
                          provider.error,
                          style: TextStyle(fontSize: 12, color: subtitleColor),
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
            await provider.loadBusinesses(city: widget.selectedCity);
          },
          child: Padding(
            padding: const EdgeInsets.all(16.0),
            child: ListView.builder(
              itemCount: businesses.length,
              itemBuilder: (context, index) {
                final business = businesses[index];
                return Container(
                  margin: const EdgeInsets.only(bottom: 12),
                  decoration: BoxDecoration(
                    color: cardBg,
                    borderRadius: BorderRadius.circular(12),
                    boxShadow: const [
                      BoxShadow(
                        color: Colors.black12,
                        blurRadius: 4,
                        offset: Offset(0, 2),
                      ),
                    ],
                  ),
                  child: InkWell(
                    onTap: () {
                      Navigator.of(context).push(
                        MaterialPageRoute(
                          builder: (context) => BusinessDetailPage(
                            businessName: business.name,
                            ownerName:
                                'Business Owner', // You may need to add member info
                            phoneNumber: business.phone,
                            whatsappNumber: business.phone,
                            email: business.email,
                            website: business.websiteUrl,
                            description: business.aboutBusiness,
                            address: business.fullAddress,
                          ),
                        ),
                      );
                    },
                    borderRadius: BorderRadius.circular(12),
                    child: Padding(
                      padding: const EdgeInsets.all(16.0),
                      child: Row(
                        children: [
                          // Business Icon
                          Container(
                            width: 60,
                            height: 60,
                            decoration: BoxDecoration(
                              color: const Color(
                                0xFF137FEC,
                              ).withValues(alpha: 0.1),
                              borderRadius: BorderRadius.circular(30),
                            ),
                            child: business.logo != null
                                ? ClipRRect(
                                    borderRadius: BorderRadius.circular(30),
                                    child: Image.network(
                                      business.logo!,
                                      fit: BoxFit.cover,
                                      errorBuilder:
                                          (context, error, stackTrace) => Icon(
                                            Icons.business,
                                            color: const Color(0xFF137FEC),
                                            size: 28,
                                          ),
                                    ),
                                  )
                                : Icon(
                                    Icons.business,
                                    color: const Color(0xFF137FEC),
                                    size: 28,
                                  ),
                          ),
                          const SizedBox(width: 16),
                          // Business Details
                          Expanded(
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text(
                                  business.name,
                                  style: TextStyle(
                                    fontSize: 16,
                                    fontWeight: FontWeight.w600,
                                    color: textColor,
                                  ),
                                  maxLines: 1,
                                  overflow: TextOverflow.ellipsis,
                                ),
                                const SizedBox(height: 4),
                                Text(
                                  business.aboutBusiness,
                                  style: TextStyle(
                                    fontSize: 14,
                                    color: subtitleColor,
                                  ),
                                  maxLines: 1,
                                  overflow: TextOverflow.ellipsis,
                                ),
                                const SizedBox(height: 4),
                                Row(
                                  children: [
                                    Icon(
                                      Icons.phone,
                                      size: 16,
                                      color: subtitleColor,
                                    ),
                                    const SizedBox(width: 4),
                                    Expanded(
                                      child: Text(
                                        business.phone,
                                        style: TextStyle(
                                          fontSize: 12,
                                          color: subtitleColor,
                                        ),
                                        overflow: TextOverflow.ellipsis,
                                      ),
                                    ),
                                    const SizedBox(width: 16),
                                    Icon(
                                      Icons.location_on,
                                      size: 16,
                                      color: subtitleColor,
                                    ),
                                    const SizedBox(width: 4),
                                    Expanded(
                                      child: Text(
                                        business.city ?? 'N/A',
                                        style: TextStyle(
                                          fontSize: 12,
                                          color: subtitleColor,
                                        ),
                                        overflow: TextOverflow.ellipsis,
                                      ),
                                    ),
                                  ],
                                ),
                              ],
                            ),
                          ),
                          // Arrow Icon
                          Icon(
                            Icons.arrow_forward_ios,
                            size: 16,
                            color: subtitleColor,
                          ),
                        ],
                      ),
                    ),
                  ),
                );
              },
            ),
          ),
        );
      },
    );
  }
}
