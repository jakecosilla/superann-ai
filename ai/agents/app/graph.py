from langgraph.graph import StateGraph, START, END
from app.state import AgentState
from typing import Dict, Any
from app.rag import rag_pipeline

def retrieve_compliance_info(state: AgentState) -> Dict[str, Any]:
    question = state.get("question", "")
    print(f"[{state.get('request_id', 'unknown')}] Retrieving RAG Knowledge for: {question}")
    docs = rag_pipeline.search(question)
    context = "\n".join(docs)
    return {"context": context, "sources": docs}

def audit_compliance(state: AgentState) -> Dict[str, Any]:
    context = state.get("context", "")
    question = state.get("question", "")
    
    print(f"[{state.get('request_id', 'unknown')}] Auditing Compliance with Context...")
    
    # Mocked compliance logic - in a real scenario, this would use an LLM or a rule engine.
    if "superfund" in question.lower() or "missing" in question.lower():
        answer = "Warning: Missing SuperFund IDs generally incur compliance penalties if not rectified within 28 days of the quarter's end. Ensure all employees have valid Member IDs.\n\nRelevant Context:\n" + context
    elif "11.5" in question:
        answer = "Compliance check passed. The superannuation guarantee rate is correctly applied at 11.5%.\n\nRelevant Context:\n" + context
    else:
        answer = "No immediate compliance violations detected based on the query. Please provide more context or a specific payroll scenario.\n\nRelevant Context:\n" + context

    return {"answer": answer}

def format_response(state: AgentState) -> Dict[str, Any]:
    print(f"[{state.get('request_id', 'unknown')}] Formatting Response...")
    return state # Passing through for now

# Define the StateGraph
workflow = StateGraph(AgentState)

# Add nodes
workflow.add_node("retrieve", retrieve_compliance_info)
workflow.add_node("audit", audit_compliance)
workflow.add_node("format", format_response)

# Add edges
workflow.add_edge(START, "retrieve")
workflow.add_edge("retrieve", "audit")
workflow.add_edge("audit", "format")
workflow.add_edge("format", END)

# Compile the graph
graph = workflow.compile()
