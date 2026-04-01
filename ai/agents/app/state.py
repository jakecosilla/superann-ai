import operator
from typing import TypedDict, Annotated, Sequence

class AgentState(TypedDict):
    question: str
    context: str | None
    answer: str | None
    sources: list[str]
    tool: str | None
    critique: str | None
    retries: Annotated[int, operator.add]
    request_id: str
