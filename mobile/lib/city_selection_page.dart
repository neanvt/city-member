import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'providers/city_provider.dart';
import 'providers/auth_provider.dart';
import 'main_tabs.dart';

class CitySelectionPage extends StatefulWidget {
  const CitySelectionPage({super.key});

  @override
  State<CitySelectionPage> createState() => _CitySelectionPageState();
}

class _CitySelectionPageState extends State<CitySelectionPage> {
  final TextEditingController _searchController = TextEditingController();

  @override
  void initState() {
    super.initState();
    // Load cities when page initializes
    WidgetsBinding.instance.addPostFrameCallback((_) {
      Provider.of<CityProvider>(context, listen: false).loadCities();
    });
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
            // Header with title
            Container(
              decoration: BoxDecoration(
                color: scaffoldBg,
                border: Border(bottom: BorderSide(color: borderColor)),
              ),
              child: Padding(
                padding: const EdgeInsets.all(16.0),
                child: Column(
                  children: [
                    // Title
                    Text(
                      'City Member',
                      style: TextStyle(
                        fontSize: 24,
                        fontWeight: FontWeight.bold,
                        color: textColor,
                      ),
                    ),
                    const SizedBox(height: 8),
                    Text(
                      'Select your city to explore organizations',
                      style: TextStyle(fontSize: 14, color: subtitleColor),
                    ),
                  ],
                ),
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
                child: Container(
                  decoration: BoxDecoration(
                    color: cardBg,
                    borderRadius: BorderRadius.circular(25),
                    border: Border.all(color: Colors.transparent),
                  ),
                  child: TextField(
                    controller: _searchController,
                    onChanged: (value) {
                      Provider.of<CityProvider>(
                        context,
                        listen: false,
                      ).searchCities(value);
                    },
                    decoration: InputDecoration(
                      hintText: 'Search cities...',
                      hintStyle: TextStyle(color: hintColor),
                      prefixIcon: Icon(Icons.search, color: hintColor),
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
              ),
            ),

            // Cities List
            Expanded(
              child: Consumer<CityProvider>(
                builder: (context, cityProvider, child) {
                  if (cityProvider.isLoading) {
                    return const Center(
                      child: CircularProgressIndicator(
                        valueColor: AlwaysStoppedAnimation<Color>(
                          Color(0xFF137FEC),
                        ),
                      ),
                    );
                  }

                  if (cityProvider.error != null) {
                    return RefreshIndicator(
                      onRefresh: () async {
                        cityProvider.loadCities();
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
                                  Icons.error_outline,
                                  color: subtitleColor,
                                  size: 64,
                                ),
                                const SizedBox(height: 16),
                                Text(
                                  cityProvider.error!,
                                  textAlign: TextAlign.center,
                                  style: TextStyle(color: subtitleColor),
                                ),
                                const SizedBox(height: 16),
                                ElevatedButton(
                                  onPressed: () {
                                    cityProvider.loadCities();
                                  },
                                  child: const Text('Retry'),
                                ),
                              ],
                            ),
                          ),
                        ),
                      ),
                    );
                  }

                  final cities = cityProvider.filteredCities;

                  if (cities.isEmpty) {
                    return RefreshIndicator(
                      onRefresh: () async {
                        cityProvider.loadCities();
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
                                  Icons.location_off,
                                  color: subtitleColor,
                                  size: 64,
                                ),
                                const SizedBox(height: 16),
                                Text(
                                  'No cities found',
                                  style: TextStyle(
                                    color: subtitleColor,
                                    fontSize: 18,
                                  ),
                                ),
                                const SizedBox(height: 8),
                                Text(
                                  'Try adjusting your search',
                                  style: TextStyle(color: hintColor, fontSize: 14),
                                ),
                              ],
                            ),
                          ),
                        ),
                      ),
                    );
                  }

                  return RefreshIndicator(
                    onRefresh: () async {
                      cityProvider.loadCities();
                    },
                    child: ListView.builder(
                      itemCount: cities.length,
                      itemBuilder: (context, index) {
                        final city = cities[index];
                        final orgCount = cityProvider.getOrganizationCount(
                          city.name,
                        );

                        return Padding(
                          padding: const EdgeInsets.symmetric(
                            horizontal: 16,
                            vertical: 8,
                          ),
                          child: InkWell(
                            onTap: () {
                              cityProvider.selectCity(city);
                              Navigator.of(context).push(
                                MaterialPageRoute(
                                  builder: (context) =>
                                      MainTabs(selectedCity: city.name),
                                ),
                              );
                            },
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
                              child: Padding(
                                padding: const EdgeInsets.all(20),
                                child: Row(
                                  children: [
                                    // City Icon
                                    Container(
                                      width: 50,
                                      height: 50,
                                      decoration: BoxDecoration(
                                        color: const Color(
                                          0xFF137FEC,
                                        ).withValues(alpha: 0.1),
                                        borderRadius: BorderRadius.circular(25),
                                      ),
                                      child: const Icon(
                                        Icons.location_city,
                                        color: Color(0xFF137FEC),
                                        size: 24,
                                      ),
                                    ),
                                    const SizedBox(width: 16),

                                    // City Info
                                    Expanded(
                                      child: Column(
                                        crossAxisAlignment:
                                            CrossAxisAlignment.start,
                                        children: [
                                          Text(
                                            city.name,
                                            style: TextStyle(
                                              fontSize: 18,
                                              fontWeight: FontWeight.w600,
                                              color: textColor,
                                            ),
                                          ),
                                          const SizedBox(height: 4),
                                          Text(
                                            city.description,
                                            style: TextStyle(
                                              fontSize: 14,
                                              color: subtitleColor,
                                            ),
                                          ),
                                          const SizedBox(height: 4),
                                          Text(
                                            '$orgCount organizations',
                                            style: TextStyle(
                                              fontSize: 12,
                                              color: hintColor,
                                            ),
                                          ),
                                        ],
                                      ),
                                    ),

                                    // Arrow Icon
                                    Icon(
                                      Icons.arrow_forward_ios,
                                      color: hintColor,
                                      size: 16,
                                    ),
                                  ],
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
}
