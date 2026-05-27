# Data Model Draft

## FeedSource

Represents a subscribed feed.

Fields:

- Id
- Title
- Url
- WebsiteUrl
- Description
- Category
- IsActive
- LastFetchAt
- CreatedAt
- UpdatedAt

## FeedItem

Represents an imported feed item.

Fields:

- Id
- FeedSourceId
- Title
- Summary
- Content
- Url
- Author
- PublishedAt
- FetchedAt
- ContentHash
- IsRead
- IsMarked
- IsArchived

## FeedItemNote

Represents a user note attached to a feed item.

Fields:

- Id
- FeedItemId
- NoteText
- CreatedAt
- UpdatedAt
- IsPinned
- Priority

## Tag

Represents a reusable tag.

Fields:

- Id
- Name
- Description
- CreatedAt

## FeedItemTag

Many-to-many relation between feed items and tags.

Fields:

- FeedItemId
- TagId

## Observation

Represents a long-running research topic.

Fields:

- Id
- Name
- Description
- Category
- Priority
- Keywords
- CreatedAt
- UpdatedAt

## FeedItemObservation

Many-to-many relation between feed items and observations.

Fields:

- FeedItemId
- ObservationId
- RelevanceLevel
- Comment

## SourceTrustProfile

Represents a user-maintained source quality profile.

Fields:

- Id
- FeedSourceId
- TrustLevel
- ScientificScore
- TechnicalScore
- Notes
- UpdatedAt

## EvidenceMarker

Represents how an article contributes to a research question or observation.

Fields:

- Id
- FeedItemId
- ObservationId
- EvidenceType
- EvidenceStrength
- Comment
- CreatedAt

## Design Note

FeedItem should not be treated as temporary cache data only. Once a user saves, annotates or links an item to an observation, it becomes a long-term knowledge object.
